using Ahatornn.TestGenerator;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests;

/// <summary>
/// Тесты на <see cref="GroupReadRepository"/>
/// </summary>
public class GroupReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly IGroupReadRepository groupReadRepository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupReadRepositoryTests"/>
    /// </summary>
    public GroupReadRepositoryTests()
    {
        groupReadRepository = new GroupReadRepository(Context);
    }

    /// <summary>
    /// Получение запросов по названию группы должно возвращать значение
    /// </summary>
    [Fact]
    public async Task GetByNameReturnValues()
    {
        // Arrange
        var externalId = Guid.NewGuid();
        var first = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.Name = "aaa";
            x.ExternalId = externalId;
        });
        var second = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.Name = "bbb";
            x.ExternalId = Guid.NewGuid();
        });
        Context.AddRange(first, second);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetByNameAsync("aaa", CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(first, TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение запросов по имени должно возвращать null
    /// </summary>
    [Fact]
    public async Task GetByNameShouldReturnEmpty()
    {
        // Arrange
        var deleted = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.Name = "aaa";
        });
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetByNameAsync("aaaf", CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetByGroupNameOrSurname должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetByGroupNameOrSurnameShouldBeEmpty()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.Name = "ИП-22-3";
            x.DeletedAt = DateTimeOffset.UtcNow;
        });
        var group2 = TestEntityProvider.Shared.Create<Group>(
            x => x.Name = "ИП-24-3");
        Context.AddRange(group1, group2);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByGroupNameOrSurnameAsync("ИП-22-3", CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetByGroupNameOrSurname должен вернуть значение по имени группы
    /// </summary>
    [Fact]
    public async Task GetByGroupNameOrSurnameShouldReturnValueByGroupName()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var group2 = TestEntityProvider.Shared.Create<Group>(
            x => x.Name = "ИП-24-3");
        Context.AddRange(group1, group2);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByGroupNameOrSurnameAsync("ИП-24-3", CancellationToken.None);

        // Assert
        result.Should().Contain(x => x.Name == "ИП-24-3");
    }

    /// <summary>
    /// GetByGroupNameOrSurname должен вернуть значение по фамилии ученика
    /// </summary>
    [Fact]
    public async Task GetByGroupNameOrSurnameShouldReturnValueBySurname()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var group2 = TestEntityProvider.Shared.Create<Group>(
            x => x.Name = "ИП-24-3");
        var learner = TestEntityProvider.Shared.Create<Learner>(x =>
        {
            x.LastName = "Петушов";
            x.GroupId = group2.Id;
            x.Group = group2;
        });
        var learner2 = TestEntityProvider.Shared.Create<Learner>(x =>
        {
            x.LastName = "Бердников";
            x.GroupId = group2.Id;
            x.Group = group2;
        });
        Context.AddRange(group1, group2, learner, learner2);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByGroupNameOrSurnameAsync("Петушов", CancellationToken.None);

        // Assert
        result.Should().Contain(x => x.Name == "ИП-24-3");
        result.First().Learners.Should().Contain(x => x.LastName == "Петушов");
    }

    /// <summary>
    /// GetAllActiveAsync должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetAllActiveAsyncShouldBeEmpty()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetAllActiveAsync должен вернуть список с данными
    /// </summary>
    [Fact]
    public async Task GetAllActiveAsyncShouldReturnValues()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>();
        var group2 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var group3 = TestEntityProvider.Shared.Create<Group>();
        Context.AddRange(group1, group2, group3);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(g => g.Id != group2.Id);
    }


    /// <summary>
    /// GetAllArchiveAsync должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetAllArchiveAsyncShouldBeEmpty()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>();
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetAllArchiveAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetAllArchiveAsync должен вернуть список с данными
    /// </summary>
    [Fact]
    public async Task GetAllArchiveAsyncShouldReturnValues()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>();
        var group2 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var group3 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(group1, group2, group3);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetAllArchiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(g => g.Id != group1.Id);
    }

    /// <summary>
    /// GetByIdAsync должен быть null
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldBeNull()
    {
        // Arrange
        var groupId = 0;

        // Act
        var result = await groupReadRepository.GetByIdAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetByIdAsync должен быть null при мягком удалении
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldBeNullBySoftDelete()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(x =>
            x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetByIdAsync(group1.Id, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetByIdAsync должен вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldReturnValue()
    {
        // Arrange
        var externalId = Guid.NewGuid();
        var group1 = TestEntityProvider.Shared.Create<Group>(x => x.ExternalId = externalId);
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByIdAsync(group1.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(group1, TableModelEquivalencyOpts);
    }

    /// <summary>
    /// GetDeletedByIdAsync должен быть null
    /// </summary>
    [Fact]
    public async Task GetDeletedByIdAsyncShouldBeNull()
    {
        // Arrange
        var groupId = 0;

        // Act
        var result = await groupReadRepository.GetByIdWithDeletedAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetDeletedByIdAsync должен вернуть значение активной группы
    /// </summary>
    [Fact]
    public async Task GetDeletedByIdAsyncShouldReturnValueActiveGroup()
    {
        // Arrange
        var externalId = Guid.NewGuid();
        var group1 = TestEntityProvider.Shared.Create<Group>(x => x.ExternalId = externalId);
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByIdWithDeletedAsync(group1.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(group1, TableModelEquivalencyOpts);
    }

    /// <summary>
    /// GetDeletedByIdAsync должен вернуть значение архивной группы
    /// </summary>
    [Fact]
    public async Task GetDeletedByIdAsyncShouldReturnValueArchiveGroup()
    {
        // Arrange
        var externalId = Guid.NewGuid();
        var group1 = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.DeletedAt = DateTimeOffset.UtcNow;
            x.ExternalId = externalId;
        });
        Context.AddRange(group1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result =
            await groupReadRepository.GetByIdWithDeletedAsync(group1.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(group1, TableModelEquivalencyOpts);
    }

    private static EquivalencyAssertionOptions<Group> TableModelEquivalencyOpts(EquivalencyAssertionOptions<Group> opts)
        => opts
            .WithStrictOrdering()
            .Excluding(x => x.GroupAssignments);
}
