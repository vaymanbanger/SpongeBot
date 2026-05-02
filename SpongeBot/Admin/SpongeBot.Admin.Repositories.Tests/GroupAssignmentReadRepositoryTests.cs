using Ahatornn.TestGenerator;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests;

/// <summary>
/// Тесты для <see cref="GroupAssignmentReadRepository"/>
/// </summary>
public class GroupAssignmentReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly IGroupAssignmentReadRepository repository;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentReadRepositoryTests"/>
    /// </summary>
    public GroupAssignmentReadRepositoryTests()
    {
        repository = new GroupAssignmentReadRepository(Context);
        entityProvider = TestEntityProvider.Shared;
    }

    /// <summary>
    /// Проверяет, что GetByGroupIdAsync возвращает задания группы, отсортированные по Order
    /// </summary>
    [Fact]
    public async Task GetByGroupIdAsync_ReturnsGroupAssignmentsOrderedByOrder()
    {
        // Arrange
        var groupId = 1;
        var assignments = new List<Assignment>
        {
            entityProvider.Create<Assignment>(x => { x.Id = 1; x.Name = "Assignment 1"; }),
            entityProvider.Create<Assignment>(x => { x.Id = 2; x.Name = "Assignment 2"; }),
            entityProvider.Create<Assignment>(x => { x.Id = 3; x.Name = "Assignment 3"; }),
            entityProvider.Create<Assignment>(x => { x.Id = 4; x.Name = "Assignment 4"; }),
        };
        var groupAssignments = new List<GroupAssignment>
        {
            entityProvider.Create<GroupAssignment>(x =>
            {
                x.Id = 1;
                x.GroupId = groupId;
                x.AssignmentId = 1;
                x.Assignment = assignments[0];
                x.Order = 2;
            }),
            entityProvider.Create<GroupAssignment>(x =>
            {
                x.Id = 2;
                x.GroupId = groupId;
                x.AssignmentId = 2;
                x.Assignment = assignments[1];
                x.Order = 1;
            }),
            entityProvider.Create<GroupAssignment>(x =>
            {
                x.Id = 3;
                x.GroupId = groupId;
                x.AssignmentId = 3;
                x.Assignment = assignments[2];
                x.Order = 3;
            }),
            entityProvider.Create<GroupAssignment>(x =>
            {
                x.Id = 4;
                x.GroupId = 2;
                x.AssignmentId = 4;
                x.Assignment = assignments[3];
                x.Order = 1;
            }) // Different group
        };

        await Context.Set<Assignment>().AddRangeAsync(assignments);
        await Context.Set<GroupAssignment>().AddRangeAsync(groupAssignments);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByGroupIdAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().HaveCount(3);
        result.Select(x => x.Id).Should().ContainInOrder(new List<int> { 2, 1, 3 });
    }

    /// <summary>
    /// Проверяет, что GetByGroupIdAsync не возвращает мягко удаленные записи
    /// </summary>
    [Fact]
    public async Task GetByGroupIdAsync_DoesNotReturnSoftDeletedRecords()
    {
        // Arrange
        var groupId = 1;
        var assignment1 = entityProvider.Create<Assignment>(x => { x.Id = 1; x.Name = "Assignment 1"; });
        var assignment2 = entityProvider.Create<Assignment>(x => { x.Id = 2; x.Name = "Assignment 2"; });
        var groupAssignment1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 1;
            x.GroupId = groupId;
            x.AssignmentId = 1;
            x.Assignment = assignment1;
            x.Order = 1;
        });
        var groupAssignment2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 2;
            x.GroupId = groupId;
            x.AssignmentId = 2;
            x.Assignment = assignment2;
            x.Order = 2;
            x.DeletedAt = DateTimeOffset.UtcNow;
        });

        await Context.Set<Assignment>().AddRangeAsync(new List<Assignment> { assignment1, assignment2 });
        await Context.Set<GroupAssignment>().AddRangeAsync(new List<GroupAssignment> { groupAssignment1, groupAssignment2 });
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByGroupIdAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Id.Should().Be(1);
    }

    /// <summary>
    /// Проверяет, что GetAvailableAssignmentsAsync возвращает задания, не входящие в группу
    /// </summary>
    [Fact]
    public async Task GetAvailableAssignmentsAsync_ReturnsAssignmentsNotInGroup()
    {
        // Arrange
        var groupId = 1;
        var assignment1 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 1;
            x.Name = "Assignment 1";
        });
        var assignment2 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 2;
            x.Name = "Assignment 2";
        });
        var assignment3 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 3;
            x.Name = "Assignment 3";
        });

        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 1;
            x.GroupId = groupId;
            x.AssignmentId = 1;
        });

        await Context.Set<Assignment>().AddRangeAsync(new List<Assignment> { assignment1, assignment2, assignment3 });
        await Context.Set<GroupAssignment>().AddAsync(groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAvailableAssignmentsAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Select(x => x.Id).Should().Contain(new List<int> { 2, 3 });
    }

    /// <summary>
    /// Проверяет, что GetAvailableAssignmentsAsync исключает мягко удаленные записи
    /// </summary>
    [Fact]
    public async Task GetAvailableAssignmentsAsync_ExcludesSoftDeletedRecords()
    {
        // Arrange
        var groupId = 1;
        var assignment1 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 1;
            x.Name = "Assignment 1";
        }); // In group, should be excluded
        var assignment2 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 2;
            x.Name = "Assignment 2";
        }); // Not in group, should be included
        var assignment3 = entityProvider.Create<Assignment>(x =>
        {
            x.Id = 3;
            x.Name = "Assignment 3";
            x.DeletedAt = DateTimeOffset.UtcNow;
        }); // Soft deleted, should be excluded

        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 1;
            x.GroupId = groupId;
            x.AssignmentId = 1;
        });

        var assignments = new List<Assignment> { assignment1, assignment2, assignment3 };
        await Context.Set<Assignment>().AddRangeAsync(assignments);
        await Context.Set<GroupAssignment>().AddAsync(groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAvailableAssignmentsAsync(groupId, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Id.Should().Be(2);
    }

    /// <summary>
    /// Проверяет, что GetByIdAsync возвращает существующее задание группы
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_ReturnsExistingGroupAssignment()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 1;
            x.GroupId = 1;
            x.AssignmentId = 1;
        });

        await Context.Set<GroupAssignment>().AddAsync(groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(1, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    /// <summary>
    /// Проверяет, что GetByIdAsync не возвращает мягко удаленные записи
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_DoesNotReturnSoftDeletedRecord()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.Id = 1;
            x.GroupId = 1;
            x.AssignmentId = 1;
            x.DeletedAt = DateTimeOffset.UtcNow;
        });

        await Context.Set<GroupAssignment>().AddAsync(groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(1, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
