using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на <see cref="AssignmentService"/>
/// </summary>
public class AssignmentServiceTests : SpongeBotContextInMemory
{
    private readonly IAssignmentService service;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentServiceTests"/>
    /// </summary>
    public AssignmentServiceTests()
    {
        var config = new MapperConfiguration(opts =>
        {
            opts.AddProfile<ServiceProfile>();
        });
        var mapper = config.CreateMapper();

        service = new AssignmentService(
            new AssignmentReadRepository(Context),
            new AssignmentWriteRepository(WriterContext),
            mapper,
            UnitOfWork);

        var nameChar = 'a';
        entityProvider = TestGeneratorFactory.Create()
            .AddPreset<Assignment>(x =>
            {
                x.Name = nameChar.ToString();
                nameChar = (char)(nameChar + 1); // Увеличение названий по алфавиту
            });
    }

    /// <summary>
    /// Получение всех запросов должно вернуть результат
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Name = "aaa");
        var second = entityProvider.Create<Assignment>(x => x.Name = "bbb");
        var deleted = entityProvider.Create<Assignment>(x =>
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
        var deleted = entityProvider.Create<Assignment>(x =>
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
    /// Получение по идентификатору должно бросать исключение для несуществующей сущности
    /// </summary>
    [Fact]
    public async Task GetByIdShouldThrowForNonExist()
    {
        // Arrange
        var deleted = entityProvider.Create<AddGroupRequest>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.GetById(deleted.Id, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
        var writtenValue = Context.Set<Assignment>().FirstOrDefault();
        writtenValue?.DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Получение по идентификатору должно вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>();
        var deleted = entityProvider.Create<Assignment>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(first, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetById(first.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(first, TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Создание запроса должно работать
    /// </summary>
    [Fact]
    public async Task CreateShouldWork()
    {
        // Arrange
        var request = entityProvider.Create<AssignmentCreateModel>();

        // Act
        var result = await service.Create(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<Assignment>().FirstOrDefault();
        writtenValue.Should().NotBeNull();
        result.Should().BeEquivalentTo(writtenValue!, TableModelEquivalencyOpts);
        result.Should().BeEquivalentTo(request, CreateModelEquivalencyOpts);
    }

    /// <summary>
    /// Обновление должно работать
    /// </summary>
    [Fact]
    public async Task UpdateShouldWork()
    {
        // Arrange
        var entity = entityProvider.Create<Assignment>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<AssignmentModel>(x => x.Id = entity.Id);

        // Act
        var result = await service.Update(request, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<Assignment>().First();
        result.Should().BeEquivalentTo(writtenValue, TableModelEquivalencyOpts);
        result.Should().BeEquivalentTo(request, opts => opts.Excluding(x => x.Picture));
    }

    /// <summary>
    /// Обновление должно бросать исключение для несуществующей сущности
    /// </summary>
    [Fact]
    public async Task UpdateShouldThrowForNonExisting()
    {
        // Arrange
        var entity = entityProvider.Create<Assignment>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<AssignmentModel>(x => x.Id = 12345);

        // Act
        var act = () => service.Update(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
        var writtenValue = Context.Set<Assignment>().First();
        writtenValue.Should().BeEquivalentTo(entity);
    }

    /// <summary>
    /// Удаление должно работать
    /// </summary>
    [Fact]
    public async Task DeleteShouldWork()
    {
        // Arrange
        var entity = entityProvider.Create<Assignment>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.Delete(entity.Id, CancellationToken.None);

        // Assert
        var writtenValue = Context.Set<Assignment>().FirstOrDefault();
        writtenValue?.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Удаление должно бросать исключение для несуществующей сущности
    /// </summary>
    [Fact]
    public async Task DeleteShouldThrowForNonExist()
    {
        // Arrange
        var entity = entityProvider.Create<Assignment>();
        Context.Add(entity);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.Delete(12345, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundException>();
        var writtenValue = Context.Set<Assignment>().FirstOrDefault();
        writtenValue?.DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Восстановление должен выбросить ошибку о несуществующем Id задания
    /// </summary>
    [Fact]
    public async Task RecoverArchiveAsyncShouldThrowExceptionById()
    {
        // Act
        var result = () => service.Recover(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// Восстановление должно заработать
    /// </summary>
    [Fact]
    public async Task RecoverShouldRecover()
    {
        // Arrange
        var entity = TestEntityProvider.Shared.Create<Assignment>(x =>
            x.DeletedAt = DateTimeOffset.UtcNow);
        await Context.AddRangeAsync(entity);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.Recover(entity.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(entity, TableModelEquivalencyOpts);
    }

    private static EquivalencyAssertionOptions<Assignment> TableModelEquivalencyOpts(EquivalencyAssertionOptions<Assignment> opts)
        => opts.WithStrictOrdering()
            .Excluding(x => x.WorkDays)
            .Excluding(x => x.DeletedAt)
            .Excluding(x => x.Picture)
            .Excluding(x => x.Checklist)
            .Excluding(x => x.TelegramPresenter)
            .Excluding(x => x.Icon);

    private static EquivalencyAssertionOptions<AssignmentCreateModel> CreateModelEquivalencyOpts(EquivalencyAssertionOptions<AssignmentCreateModel> opts)
        => opts.WithoutStrictOrdering()
            .Excluding(x => x.Picture);
}
