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
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на <see cref="LearnerService"/>
/// </summary>
public class LearnerServiceTests : SpongeBotContextInMemory
{
    private readonly ILearnerService service;
    private readonly TestEntityProvider entityProvider;
    private readonly Group group;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerServiceTests"/>
    /// </summary>
    public LearnerServiceTests()
    {
        var mapper = new MapperConfiguration(opts => opts.AddProfile<ServiceProfile>()).CreateMapper();
        service = new LearnerService(new LearnerReadRepository(Context),
            new LearnerWriteRepository(WriterContext),
            new GroupReadRepository(Context),
            mapper,
            UnitOfWork);
        var nameChar = 'a';
        entityProvider = TestGeneratorFactory.Create();
        group = entityProvider.Create<Group>();
        entityProvider.AddPreset<Learner>(x =>
        {
            x.FirstName = nameChar.ToString();
            x.LastName = nameChar.ToString();
            nameChar++;
            x.Group = group;
        });
    }

    /// <summary>
    /// Получение всех студентов группы должно возвращать студентов вместе с удаленными
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnAllWithDeleted()
    {
        // Arrange
        var first = entityProvider.Create<Learner>(x => x.Group = group);
        var deleted = entityProvider.Create<Learner>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Group = group;
        });
        Context.AddRange(first, deleted, group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetAll(group.Id, new(), CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first, deleted], ServiceTableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех студентов группы должно возвращать студентов без удалённых
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnAllWithoutDeleted()
    {
        // Arrange
        var first = entityProvider.Create<Learner>(x => x.Group = group);
        var deleted = entityProvider.Create<Learner>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Group = group;
        });
        Context.AddRange(first, deleted, group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetAll(group.Id, new(false), CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first], ServiceTableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех студентов группы должно возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<Learner>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Group = group;
        });
        Context.AddRange(deleted, group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await service.GetAll(group.Id, new(false), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Обновление должно работать
    /// </summary>
    [Fact]
    public async Task UpdateShouldWork()
    {
        // Arrange
        var entity = entityProvider.Create<Learner>(x => x.Group = group);
        Context.AddRange(entity, group);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<LearnerModelWithId>(x => x.Id = entity.Id);

        // Act
        var result = await service.Update(request, CancellationToken.None);

        // Assert
        var entityAfterAct = Context.Set<Learner>().First();
        result.Should().BeEquivalentTo(request);
        result.Should().BeEquivalentTo(entityAfterAct, ServiceTableModelEquivalencyOpts);
    }

    /// <summary>
    /// Обновление должно бросать исключение для несуществующей записи
    /// </summary>
    [Fact]
    public async Task UpdateShouldThrowForNonExist()
    {
        // Arrange
        var entity = entityProvider.Create<Learner>(x => x.Group = group);
        Context.AddRange(entity, group);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<LearnerModelWithId>();

        // Act
        var act = () => service.Update(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBobNotFoundException>();
        var entityAfterAct = Context.Set<Learner>().First();
        entityAfterAct.Should().BeEquivalentTo(entity, opts => opts.Excluding(x => x.Group));
    }

    /// <summary>
    /// Создание должно работать
    /// </summary>
    [Fact]
    public async Task CreateShouldWork()
    {
        // Arrange
        Context.AddRange(group);
        await UnitOfWork.SaveChangesAsync();
        var request = entityProvider.Create<GroupLearnerCreateModel>(x => x.GroupId = group.Id);

        // Act
        var result = await service.Create(request, CancellationToken.None);

        // Assert
        var entity = Context.Set<Learner>().FirstOrDefault();
        entity.Should().BeEquivalentTo(request);
        entity.Should().BeEquivalentTo(result);
    }

    /// <summary>
    /// Создание должно бросать исключение для несуществующей группы
    /// </summary>
    [Fact]
    public async Task CreateShouldThrowForNonExistGroup()
    {
        // Arrange
        var request = entityProvider.Create<GroupLearnerCreateModel>(x => x.GroupId = 100);

        // Act
        var act = () => service.Create(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBobNotFoundException>();
    }

    /// <summary>
    /// Удаление должно работать
    /// </summary>
    [Fact]
    public async Task DeleteShouldWork()
    {
        // Arrange
        var first = entityProvider.Create<Learner>();
        Context.AddRange(first, group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.Delete(first.Id, CancellationToken.None);

        // Assert
        Context.Set<Learner>().FirstOrDefault()?.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Удаление должно бросать исключение для несуществующего студента
    /// </summary>
    [Fact]
    public async Task DeleteShouldThrowForNonExist()
    {
        // Arrange
        var first = entityProvider.Create<Learner>();
        Context.AddRange(first, group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.Delete(26, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBobNotFoundException>();
        Context.Set<Learner>().FirstOrDefault()?.DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Восстановление должно работать
    /// </summary>
    [Fact]
    public async Task RecoverShouldWork()
    {
        // Arrange
        var first = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(first);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.Recover(first.Id, CancellationToken.None);

        // Assert
        Context.Set<Learner>().First().DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Восстановление должно бросать исключение для несуществующего студента
    /// </summary>
    [Fact]
    public async Task RecoverShouldThrowForNonExist()
    {
        // Arrange
        var first = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(first);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.Recover(123, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBobNotFoundException>();
        Context.Set<Learner>().First().DeletedAt.Should().NotBeNull();
    }

    private static EquivalencyAssertionOptions<Learner> ServiceTableModelEquivalencyOpts(EquivalencyAssertionOptions<Learner> opts)
        => opts.Excluding(x => x.GroupId)
            .Excluding(x => x.Group)
            .WithStrictOrdering();
}
