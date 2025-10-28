using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на сервис групп
/// </summary>
public class GroupServiceTests : SpongeBotContextInMemory
{
    private readonly IGroupService groupService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupServiceTests"/>
    /// </summary>
    public GroupServiceTests()
    {
        var config = new MapperConfiguration(opts =>
        {
            opts.AddProfile<ServiceProfile>();
        });
        var mapper = config.CreateMapper();
        groupService = new GroupService(new GroupReadRepository(Context), mapper);
    }

    /// <summary>
    /// GetAllAsync должен вернуть значения
    /// </summary>
    [Fact]
    public async Task GetAllAsyncShouldReturnValues()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        var testGroup1 = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup, testGroup1);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetAllAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
    }

    /// <summary>
    /// GetAllAsync должен быть пустым
    /// </summary>
    [Fact]
    public async Task GetAllAsyncShouldBeEmpty()
    {
        // Act
        var result = await groupService.GetAllAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }
}
