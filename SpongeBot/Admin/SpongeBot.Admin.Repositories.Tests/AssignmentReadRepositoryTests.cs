using Ahatornn.TestGenerator;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests;

/// <summary>
/// Тесты на <see cref="AssignmentReadRepositoryTests"/>
/// </summary>
public class AssignmentReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly IAssignmentReadRepository repository;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentReadRepositoryTests"/>
    /// </summary>
    public AssignmentReadRepositoryTests()
    {
        repository = new AssignmentReadRepository(Context);
        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Получение всех запросов должно возвращать значения
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnValues()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Name = "aaaa");
        var second = entityProvider.Create<Assignment>(x => x.Name = "bbb");
        var deleted = entityProvider.Create<Assignment>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Name = "bbbb";
        });
        Context.AddRange(first, second, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(new AssignmentFilter { Name = "bbb" }, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([second], TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех запросов должно возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<Assignment>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(new AssignmentFilter(), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение запроса по идентификатору должно возвращать значение
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Id = 1);
        Context.AddRange(first);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetById(first.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(first);
    }

    /// <summary>
    /// Получение запроса по идентификатору должно возвращать null
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnNull()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Id = 1);
        var deleted = entityProvider.Create<Assignment>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Id = 8;
        });
        Context.AddRange(first, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetById(12345, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    private static EquivalencyAssertionOptions<Assignment> TableModelEquivalencyOpts(EquivalencyAssertionOptions<Assignment> opts)
        => opts
            .WithStrictOrdering()
            .Excluding(x => x.Checklist)
            .Excluding(x => x.Picture)
            .Excluding(x => x.WorkDays)
            .Excluding(x => x.TelegramPresenter)
            .Excluding(x => x.DeletedAt)
            .Excluding(x => x.Icon)
            .Excluding(x => x.GroupAssignments);

    /// <summary>
    /// Получение данных назначений заданий группы должно возвращать значения
    /// </summary>
    [Fact]
    public async Task GetGroupAssignmentsDataAsyncShouldReturnValues()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>(x => x.Name = "test");
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Assignment = assignment;
            x.Color = "#FF0000";
        });
        group.GroupAssignments = [groupAssignment];

        Context.AddRange(group, assignment, groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetGroupAssignmentsAsync(group.Id, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Should().BeEquivalentTo(new
        {
            Assignment = new { Name = "test" },
            Color = "#FF0000",
            AssignmentId = assignment.Id,
        }, opts => opts.ExcludingMissingMembers());
    }

    /// <summary>
    /// Получение данных назначений заданий группы должно возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetGroupAssignmentsDataAsyncShouldReturnEmpty()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        Context.AddRange(group);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetGroupAssignmentsAsync(group.Id, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение данных назначений заданий группы должно возвращать отсортированные данные по Order
    /// </summary>
    [Fact]
    public async Task GetGroupAssignmentsDataAsyncShouldReturnSortedByOrder()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>(x => x.Name = "first");
        var assignment2 = entityProvider.Create<Assignment>(x => x.Name = "second");
        var assignment3 = entityProvider.Create<Assignment>(x => x.Name = "third");
        var groupAssignment1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Assignment = assignment1;
            x.Order = 3;
        });
        var groupAssignment2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Assignment = assignment2;
            x.Order = 1;
        });
        var groupAssignment3 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Assignment = assignment3;
            x.Order = 2;
        });
        group.GroupAssignments = [groupAssignment1, groupAssignment2, groupAssignment3];

        Context.AddRange(group, assignment1, assignment2, assignment3, groupAssignment1, groupAssignment2, groupAssignment3);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetGroupAssignmentsAsync(group.Id, CancellationToken.None);

        // Assert
        result.Should().HaveCount(3);
        result.Select(x => x.Order).Should().BeInAscendingOrder();
        result.Should()
            .ContainSingle(x => x.Assignment != null && x.Assignment.Name == "second")
            .And.ContainSingle(x => x.Assignment != null && x.Assignment.Name == "first");
    }
}
