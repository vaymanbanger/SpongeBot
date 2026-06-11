using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using FluentAssertions.Equivalency;
using Microsoft.Extensions.Logging.Abstractions;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на <see cref="AddGroupRequestService"/>
/// </summary>
public class AddGroupRequestServiceTests : SpongeBotContextInMemory
{
    private readonly IAddGroupRequestService service;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestServiceTests"/>
    /// </summary>
    public AddGroupRequestServiceTests()
    {
        var expression = new MapperConfigurationExpression();
        expression.AddProfile<ServiceProfile>();

        var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();

        service = new AddGroupRequestService(
            new AddGroupRequestReadRepository(Context),
            new AddGroupRequestWriteRepository(WriterContext),
            mapper,
            UnitOfWork,
            new GroupWriteRepository(WriterContext),
            new LearnerWriteRepository(WriterContext),
            new GroupReadRepository(Context));

        var nameChar = 'a';
        entityProvider = TestGeneratorFactory.Create().AddPreset<AddGroupRequest>(x =>
        {
            x.Name = nameChar.ToString();
            nameChar = (char)(nameChar + 1); // Увеличение названий по алфавиту
        });
    }

    /// <summary>
    /// Принятие запроса должно выбросить исключение, если запрос не найден
    /// </summary>
    [Fact]
    public async Task AcceptShouldThrowIfRequestNotFound()
    {
        // Arrange
        var acceptModel = new AddGroupRequestModelForAccept
        {
            Id = 213123
        };

        // Act
        var act = () => service.Accept(acceptModel, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// Принятие запроса должно успешно создать группу и удалить запрос
    /// </summary>
    [Fact]
    public async Task AcceptShouldWork()
    {
        // Arrange
        var request = entityProvider.Create<AddGroupRequest>();
        Context.Add(request);
        await UnitOfWork.SaveChangesAsync();

        var acceptModel = new AddGroupRequestModelForAccept
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description,
            TelegramChatId = request.TelegramChatId,
            Learners = [new LearnerCreateModel
                {
                    FirstName = "Роберто",
                    LastName = "Вариньо",
                    Patronymic = "Алексеевич"
                }]
        };

        // Act
        var result = await service.Accept(acceptModel, CancellationToken.None);

        // Assert
        var group = Context.Set<Group>().FirstOrDefault();
        group!.Name.Should().Be(acceptModel.Name);

        var deletedRequest = Context.Set<AddGroupRequest>().FirstOrDefault();
        deletedRequest?.DeletedAt.Should().NotBeNull();

        result.Should().NotBeNull()
                    .And.BeEquivalentTo(new
                    {
                        acceptModel.Name,
                        acceptModel.TelegramChatId
                    });
    }

    /// <summary>
    /// Принятие запроса должно выбросить оишбку, если группа с таким именем уже есть
    /// </summary>
    [Fact]
    public async Task AcceptShouldThrowExceptionWhenNameIsSame()
    {
        // Arrange
        var group = entityProvider.Create<Group>(x => x.Name = "F");
        var request = entityProvider.Create<AddGroupRequest>(x => x.Name = "G");
        Context.AddRange(request, group);
        await UnitOfWork.SaveChangesAsync();

        var acceptModel = new AddGroupRequestModelForAccept
        {
            Id = request.Id,
            Name = "F"
        };

        // Act
        var result = () => service.Accept(acceptModel, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// Принятие запроса должно создать группу с learners без дублирования
    /// </summary>
    [Fact]
    public async Task AcceptShouldCreateGroupWithLearnersWithoutDuplication()
    {
        // Arrange
        var request = entityProvider.Create<AddGroupRequest>();
        Context.Add(request);
        await UnitOfWork.SaveChangesAsync();

        var acceptModel = new AddGroupRequestModelForAccept
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description,
            TelegramChatId = request.TelegramChatId,
            Learners =
            [
                new LearnerCreateModel { FirstName = "Иван", LastName = "Иванов", Patronymic = "Иванович" },
                new LearnerCreateModel { FirstName = "Пётр", LastName = "Петров" },
            ]
        };

        // Act
        var result = await service.Accept(acceptModel, CancellationToken.None);

        // Assert
        var group = Context.Set<Group>().FirstOrDefault();
        group.Should().NotBeNull();
        var learners = Context.Set<Learner>().ToList();
        learners.Should().HaveCount(2, $"expected 2 learners but found {learners.Count}: {string.Join(", ", learners.Select(l => $"{l.FirstName} {l.LastName} (GroupId={l.GroupId})"))}");
        learners.First().FirstName.Should().Be("Иван");
        learners.Last().FirstName.Should().Be("Пётр");
    }

    /// <summary>
    /// Получение всех запросов должно вернуть результат
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<AddGroupRequest>(x => x.Name = "aaa");
        var second = entityProvider.Create<AddGroupRequest>(x => x.Name = "bbb");
        var deleted = entityProvider.Create<AddGroupRequest>(x =>
        {
            x.Name = "aaa";
            x.DeletedAt = DateTimeOffset.Now;
        });
        Context.AddRange(first, second, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetAll(new() { Name = "aa" }, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first], TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех запросов должно вернуть пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<AddGroupRequest>(x =>
        {
            x.Name = "aaa";
            x.DeletedAt = DateTimeOffset.Now;
        });
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetAll(new() { Name = "aa" }, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение по идентификатору должно вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<AddGroupRequest>();
        var deleted = entityProvider.Create<AddGroupRequest>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(first, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetById(first.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(first, FullModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение по идентификатору должно вернуть null
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnNull()
    {
        // Arrange
        var deleted = entityProvider.Create<AddGroupRequest>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetById(deleted.Id, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Создание запроса должно работать
    /// </summary>
    [Fact]
    public async Task CreateShouldWork()
    {
        // Arrange
        var request = entityProvider.Create<CreateAddGroupRequestModel>();

        // Act
        var result = await service.Create(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<AddGroupRequest>().FirstOrDefault();
        writtenValue.Should().NotBeNull();
        result.Should().BeEquivalentTo(writtenValue!, FullModelEquivalencyOpts);
        result.Should().BeEquivalentTo(request);
    }

    /// <summary>
    /// Обновление должно работать
    /// </summary>
    [Fact]
    public async Task UpdateShouldWork()
    {
        // Arrange
        var entity = entityProvider.Create<AddGroupRequest>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<AddGroupRequestModel>(x => x.Id = entity.Id);

        // Act
        var result = await service.Update(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<AddGroupRequest>().First();
        result.Should().BeEquivalentTo(writtenValue, FullModelEquivalencyOpts);
        result.Should().BeEquivalentTo(request);
    }

    /// <summary>
    /// Обновление должно бросать исключение для несуществующей сущности
    /// </summary>
    [Fact]
    public async Task UpdateShouldThrowForNonExisting()
    {
        // Arrange
        var entity = entityProvider.Create<AddGroupRequest>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<AddGroupRequestModel>(x => x.Id = 12345);

        // Act
        var act = () => service.Update(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
        var writtenValue = Context.Set<AddGroupRequest>().First();
        writtenValue.Should().BeEquivalentTo(entity);
    }

    /// <summary>
    /// Обновление должно сохранять неизменными поля, не указанные в модели
    /// </summary>
    [Fact]
    public async Task UpdateShouldPreserveUnchangedFields()
    {
        // Arrange
        var entity = entityProvider.Create<AddGroupRequest>(x =>
        {
            x.Learners = "Студент Один\nСтудент Два";
            x.LearnersCount = 2;
        });
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();
        var originalLearners = entity.Learners;
        var request = entityProvider.Create<AddGroupRequestModel>(x =>
        {
            x.Id = entity.Id;
            x.Name = "UpdatedName";
            x.Learners = "Новый Студент";
        });

        // Act
        await service.Update(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<AddGroupRequest>().First();
        writtenValue.Name.Should().Be("UpdatedName");
        writtenValue.Learners.Should().Be("Новый Студент");
        writtenValue.LearnersCount.Should().Be(1);
        writtenValue.Id.Should().Be(entity.Id);
    }

    /// <summary>
    /// Удаление должно работать
    /// </summary>
    [Fact]
    public async Task DeleteShouldWork()
    {
        // Arrange
        var entity = entityProvider.Create<AddGroupRequest>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.Delete(entity.Id, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<AddGroupRequest>().FirstOrDefault();
        writtenValue?.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Удаление должно бросать исключение для несуществующей сущности
    /// </summary>
    [Fact]
    public async Task DeleteShouldThrowForNonExist()
    {
        // Arrange
        var entity = entityProvider.Create<AddGroupRequest>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.Delete(12345, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
        var writtenValue = Context.Set<AddGroupRequest>().FirstOrDefault();
        writtenValue?.DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Создание должно обрабатывать поле со студентами
    /// </summary>
    [Fact]
    public async Task CreateShouldProcessLearners()
    {
        // Arrange
        var request = entityProvider.Create<CreateAddGroupRequestModel>(x =>
        {
            x.Learners =
                """
                Аааа Ааааа

                Аоалоа Лавдыаоды
                """;
        });

        // Act
        _ = await service.Create(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<AddGroupRequest>().FirstOrDefault();
        writtenValue?.Learners.Should()
            .Be(
                """
                Аааа Ааааа
                Аоалоа Лавдыаоды
                """);
        writtenValue?.LearnersCount.Should().Be(2);
    }

    private static EquivalencyAssertionOptions<AddGroupRequest> TableModelEquivalencyOpts(EquivalencyAssertionOptions<AddGroupRequest> opts)
        => opts.WithStrictOrdering()
            .Excluding(x => x.Learners)
            .Excluding(x => x.TelegramChatId)
            .Excluding(x => x.DeletedAt);

    private static EquivalencyAssertionOptions<AddGroupRequest> FullModelEquivalencyOpts(EquivalencyAssertionOptions<AddGroupRequest> opts)
        => opts.WithStrictOrdering()
            .Excluding(x => x.DeletedAt)
            .Excluding(x => x.LearnersCount);
}
