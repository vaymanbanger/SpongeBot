using Ahatornn.TestGenerator;
using FluentAssertions;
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
    /// GetAllActiveAsync должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetAllActiveAsyncShouldBeEmpty()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>(
            x=> x.DeletedAt = DateTimeOffset.UtcNow);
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
            x=> x.DeletedAt = DateTimeOffset.UtcNow);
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
            x=> x.DeletedAt = DateTimeOffset.UtcNow);
        var group3 = TestEntityProvider.Shared.Create<Group>(
            x=> x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(group1, group2, group3);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetAllArchiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(g => g.Id != group1.Id);
    }
}
