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
    /// GetAllAsync должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetAllAsyncShouldBeEmpty()
    {
        // Act
        var result =
            await groupReadRepository.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetAllAsync должен вернуть список с данными
    /// </summary>
    [Fact]
    public async Task GetAllAsyncShouldReturnValues()
    {
        // Arrange
        var group1 = TestEntityProvider.Shared.Create<Group>();
        var group2 = TestEntityProvider.Shared.Create<Group>();
        var group3 = TestEntityProvider.Shared.Create<Group>();
        Context.AddRange(group1, group2, group3);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupReadRepository.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(3);
    }
}
