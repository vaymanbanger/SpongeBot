using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на <see cref="GroupAssignmentService"/>
/// </summary>
public class GroupAssignmentServiceTests : SpongeBotContextInMemory
{
    private readonly int defaultStep = 1_000_000;

    private readonly IGroupAssignmentService service;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentServiceTests"/>
    /// </summary>
    public GroupAssignmentServiceTests()
    {
        var expression = new MapperConfigurationExpression();
        expression.AddProfile<ServiceProfile>();

        var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();

        service = new GroupAssignmentService(
            new GroupAssignmentReadRepository(Context),
            new GroupAssignmentWriteRepository(WriterContext),
            new GroupReadRepository(Context),
            new AssignmentReadRepository(Context),
            mapper,
            UnitOfWork);

        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Пустой список, Order = 0 → new_order = 0 + STEP = 1_000_000
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldWork_WhenListEmpty()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = 0;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstOrDefaultAsync(CancellationToken.None);
        result.Should().NotBeNull();
        result!.Order.Should().Be(defaultStep);
    }

    /// <summary>
    /// В начало при наличии [3_000_000], Order = 0 → (0 + 3_000_000) / 2 = 1_500_000
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldInsertAtBeginning_WhenOrderZero()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var existing = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 3;
        });
        Context.Add(existing);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 0;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[0].Order.Should().Be(1_500_000);
        results[1].Order.Should().Be(defaultStep * 3);
    }

    /// <summary>
    /// В конец, последний [5_000_000], Order = 5_000_000 → 5_000_000 + STEP = 6_000_000
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldInsertAtEnd_WhenNoRightNeighbor()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var existing = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 5;
        });
        Context.Add(existing);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 5;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[1].Order.Should().Be(defaultStep * 6);
    }

    /// <summary>
    /// В середину, между 2_000_000 и 4_000_000 → (2_000_000 + 4_000_000) / 2 = 3_000_000
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldInsertInMiddle()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        var assignment3 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2, assignment3);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 2;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 4;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = defaultStep * 2;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        results[0].Order.Should().Be(defaultStep * 2);
        results[1].Order.Should().Be(defaultStep * 3);
        results[2].Order.Should().Be(defaultStep * 4);
    }

    /// <summary>
    /// Gap исчерпан (2_000_000 и 2_000_001), Order = 2_000_000 → ребалансировка
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldRebalance_WhenGapExhausted()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        var assignment3 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2, assignment3);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = 2_000_000;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 2_000_001;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = 2_000_000;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        var orders = results.Select(x => x.Order).ToList();
        orders.Should().BeInAscendingOrder();
        orders.Distinct().Should().HaveCount(3);
        orders[0].Should().Be(defaultStep * 1);
        orders[1].Should().Be(defaultStep * 2);
        orders[2].Should().Be(defaultStep * 3);
    }

    /// <summary>
    /// Несуществующая группа → исключение
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldThrow_WhenGroupNotFound()
    {
        // Arrange
        var assignment = entityProvider.Create<Assignment>();
        Context.Add(assignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = -1;
            x.AssignmentId = assignment.Id;
        });

        // Act
        var act = () => service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<Group>>();
    }

    /// <summary>
    /// Несуществующее задание → исключение
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldThrow_WhenAssignmentNotFound()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        Context.Add(group);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = -1;
        });

        // Act
        var act = () => service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<Assignment>>();
    }

    /// <summary>
    /// Повторное добавление задания → исключение
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldThrow_WhenAlreadyInGroup()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var existing = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
        });
        Context.Add(existing);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = 0;
        });

        // Act
        var act = () => service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// Обновление Color, RateType, дат
    /// </summary>
    [Fact]
    public async Task EditGroupAssignment_ShouldUpdateFields()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
            x.Color = "red";
            x.RateType = RateType.Binary;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var newStartDate = DateTimeOffset.UtcNow;
        var newEndDate = DateTimeOffset.UtcNow.AddDays(7);

        var model = entityProvider.Create<GroupAssignmentEditModel>(x =>
        {
            x.Id = ga.Id;
            x.AssignmentId = assignment.Id;
            x.Color = "blue";
            x.RateType = RateType.FivePointScale;
            x.StartDate = newStartDate;
            x.EndDate = newEndDate;
        });

        // Act
        await service.EditGroupAssignment(model, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.Color.Should().Be("blue");
        result.RateType.Should().Be(RateType.FivePointScale);
        result.StartDate.Should().Be(newStartDate);
        result.EndDate.Should().Be(newEndDate);
    }

    /// <summary>
    /// Редактирование без перемещения не меняет Order
    /// </summary>
    [Fact]
    public async Task EditGroupAssignmentShouldNotChangeOrderWhenEditingWithoutMovement()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
            x.Color = "red";
            x.RateType = RateType.Binary;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var newStartDate = DateTimeOffset.UtcNow;
        var newEndDate = DateTimeOffset.UtcNow.AddDays(7);

        var model = entityProvider.Create<GroupAssignmentEditModel>(x =>
        {
            x.Id = ga.Id;
            x.AssignmentId = assignment.Id;
            x.Color = "blue";
            x.RateType = RateType.FivePointScale;
            x.StartDate = newStartDate;
            x.EndDate = newEndDate;
        });

        // Act
        await service.EditGroupAssignment(model, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.Order.Should().Be(defaultStep);
        result.Color.Should().Be("blue");
        result.RateType.Should().Be(RateType.FivePointScale);
        result.StartDate.Should().Be(newStartDate);
        result.EndDate.Should().Be(newEndDate);
    }

    /// <summary>
    /// Несуществующий GroupAssignment → исключение
    /// </summary>
    [Fact]
    public async Task EditGroupAssignment_ShouldThrow_WhenNotFound()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentEditModel>(x => x.Id = -1);

        // Act
        var act = () => service.EditGroupAssignment(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// Перемещение: Order = 0, в группе [1_000_000] → вставка в начало: (0 + 1_000_000) / 2 = 500_000
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldInsertAtBeginning_WhenOrderZero()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 2;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;
            x.NewOrder = 0;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[0].Order.Should().Be(500_000);
        results[1].Order.Should().Be(defaultStep);
    }

    /// <summary>
    /// Перемещение: вставка между двумя элементами → среднее арифметическое
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldInsertInMiddle()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        var assignment3 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2, assignment3);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 3;
        });
        var ga3 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = defaultStep * 5;
        });
        Context.AddRange(ga1, ga2, ga3);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;
            x.NewOrder = defaultStep * 3;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        results[0].Order.Should().Be(defaultStep * 3);
        results[1].Order.Should().Be((defaultStep * 3 + defaultStep * 5) / 2);
        results[2].Order.Should().Be(defaultStep * 5);
    }

    /// <summary>
    /// Перемещение: правого соседа нет → Order + STEP
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldInsertAtEnd_WhenNoRightNeighbor()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 3;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;
            x.NewOrder = defaultStep * 3;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[0].Order.Should().Be(defaultStep * 3);
        results[1].Order.Should().Be(defaultStep * 4);
    }

    /// <summary>
    /// Перемещение: Gap исчерпан → ребалансировка
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldRebalance_WhenGapExhausted()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        var assignment3 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2, assignment3);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = 2_000_000;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 2_000_001;
        });
        var ga3 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = 3_000_000;
        });
        Context.AddRange(ga1, ga2, ga3);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga3.Id;
            x.NewOrder = 2_000_000;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        var orders = results.Select(x => x.Order).ToList();
        orders.Should().BeInAscendingOrder();
        orders.Distinct().Should().HaveCount(3);
        orders[0].Should().Be(defaultStep * 1);
        orders[1].Should().Be(defaultStep * 2);
        orders[2].Should().Be(defaultStep * 3);
    }

    /// <summary>
    /// Несуществующий → исключение
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldThrow_WhenNotFound()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = -1;
            x.NewOrder = 1000;
        });

        // Act
        var act = () => service.MoveAssignment(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// Перемещение влево: средний элемент перемещается между первым и вторым
    /// </summary>
    [Fact]
    public async Task MoveAssignmentShouldChangePositionWhenMovingLeft()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignments = Enumerable.Range(0, 3)
            .Select(_ => entityProvider.Create<Assignment>())
            .ToList();
        Context.Add(group);
        Context.AddRange(assignments);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[0].Id;
            x.Order = defaultStep * 1;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[1].Id;
            x.Order = defaultStep * 3;
        });
        var ga3 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[2].Id;
            x.Order = defaultStep * 5;
        });
        Context.AddRange(ga1, ga2, ga3);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga2.Id;  // Move middle to left
            x.NewOrder = defaultStep * 1;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        results[0].Id.Should().Be(ga1.Id);  // First unchanged
        results[1].Id.Should().Be(ga2.Id);  // Moved to second position
        results[2].Id.Should().Be(ga3.Id);  // Last unchanged
    }

    /// <summary>
    /// Перемещение вправо: первый элемент перемещается между первым и вторым
    /// </summary>
    [Fact]
    public async Task MoveAssignmentShouldChangePositionWhenMovingRight()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignments = Enumerable.Range(0, 3)
            .Select(_ => entityProvider.Create<Assignment>())
            .ToList();
        Context.Add(group);
        Context.AddRange(assignments);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[0].Id;
            x.Order = defaultStep * 1;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[1].Id;
            x.Order = defaultStep * 3;
        });
        var ga3 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignments[2].Id;
            x.Order = defaultStep * 5;
        });
        Context.AddRange(ga1, ga2, ga3);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;  // Move first to right
            x.NewOrder = defaultStep * 3;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(3);
        results[0].Id.Should().Be(ga2.Id);  // Now first
        results[1].Id.Should().Be(ga1.Id);  // Moved to second position
        results[2].Id.Should().Be(ga3.Id);  // Last unchanged
    }

    /// <summary>
    /// Перемещение первого элемента влево: он остаётся первым
    /// </summary>
    [Fact]
    public async Task MoveAssignmentShouldStayFirstWhenMovingFromFirst()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 1;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 3;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;  // Move first element
            x.NewOrder = 0;  // Try to move further left
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[0].Id.Should().Be(ga1.Id);  // Still first
        results[1].Id.Should().Be(ga2.Id);  // Still second
        results[0].Order.Should().BeLessThan(results[1].Order);
    }

    /// <summary>
    /// Перемещение последнего элемента вправо: он остаётся последним
    /// </summary>
    [Fact]
    public async Task MoveAssignmentShouldStayLastWhenMovingFromLast()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment1 = entityProvider.Create<Assignment>();
        var assignment2 = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment1, assignment2);
        await UnitOfWork.SaveChangesAsync();

        var ga1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Order = defaultStep * 1;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 3;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga2.Id;  // Move last element
            x.NewOrder = defaultStep * 3;  // Try to move further right (or stay at same position)
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[0].Id.Should().Be(ga1.Id);  // Still first
        results[1].Id.Should().Be(ga2.Id);  // Still last
        results[1].Order.Should().BeGreaterThan(results[0].Order);
    }

    /// <summary>
    /// Мягкое удаление (DeletedAt проставляется)
    /// </summary>
    [Fact]
    public async Task DeleteGroupAssignment_ShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.DeleteGroupAssignment(ga.Id, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstOrDefaultAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Несуществующий → исключение
    /// </summary>
    [Fact]
    public async Task DeleteGroupAssignment_ShouldThrow_WhenNotFound()
    {
        // Arrange
        var targetId = -1;

        // Act
        var act = () => service.DeleteGroupAssignment(targetId, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// Успешный запуск задания
    /// </summary>
    [Fact]
    public async Task StartAssignmentAsyncShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var startDate = DateTimeOffset.UtcNow;
        var endDate = DateTimeOffset.UtcNow.AddDays(7);
        var model = new GroupAssignmentStartModel
        {
            GroupAssignmentId = ga.Id,
            StartDate = startDate,
            EndDate = endDate
        };

        // Act
        await service.StartAssignmentAsync(model, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.StartDate.Should().Be(startDate);
        result.EndDate.Should().Be(endDate);
    }

    /// <summary>
    /// Запуск несуществующего задания → исключение
    /// </summary>
    [Fact]
    public async Task StartAssignmentAsyncShouldThrow_WhenNotFound()
    {
        // Arrange
        var model = new GroupAssignmentStartModel
        {
            GroupAssignmentId = -1,
            StartDate = DateTimeOffset.UtcNow,
            EndDate = DateTimeOffset.UtcNow.AddDays(7)
        };

        // Act
        var act = () => service.StartAssignmentAsync(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// Запуск уже запущенного задания → исключение
    /// </summary>
    [Fact]
    public async Task StartAssignmentAsyncShouldThrow_WhenAlreadyStarted()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
            x.StartDate = DateTimeOffset.UtcNow;
            x.EndDate = DateTimeOffset.UtcNow.AddDays(7);
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var model = new GroupAssignmentStartModel
        {
            GroupAssignmentId = ga.Id,
            StartDate = DateTimeOffset.UtcNow,
            EndDate = DateTimeOffset.UtcNow.AddDays(14)
        };

        // Act
        var act = () => service.StartAssignmentAsync(model, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// Успешная отмена задания
    /// </summary>
    [Fact]
    public async Task StopAssignmentAsyncShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
            x.StartDate = DateTimeOffset.UtcNow;
            x.EndDate = DateTimeOffset.UtcNow.AddDays(7);
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await service.StopAssignmentAsync(ga.Id, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.StartDate.Should().BeNull();
        result.EndDate.Should().BeNull();
    }

    /// <summary>
    /// Отмена несуществующего задания → исключение
    /// </summary>
    [Fact]
    public async Task StopAssignmentAsyncShouldThrow_WhenNotFound()
    {
        // Arrange
        // Act
        var act = () => service.StopAssignmentAsync(-1, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// Отмена незапущенного задания → исключение
    /// </summary>
    [Fact]
    public async Task StopAssignmentAsyncShouldThrow_WhenNotStarted()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.StopAssignmentAsync(ga.Id, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// Отмена просроченного задания → исключение
    /// </summary>
    [Fact]
    public async Task StopAssignmentAsyncShouldThrow_WhenAssignmentExpired()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Order = defaultStep;
            x.StartDate = DateTimeOffset.UtcNow.AddDays(-14);
            x.EndDate = DateTimeOffset.UtcNow.AddDays(-1);
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => service.StopAssignmentAsync(ga.Id, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }
}
