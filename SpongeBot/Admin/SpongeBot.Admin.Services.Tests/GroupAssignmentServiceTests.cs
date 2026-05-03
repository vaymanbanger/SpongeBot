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
    /// Добавление задания в пустую группу → Order = 1_000_000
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
    /// Добавление задания с уникальным Order → без redistribution
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldWork_WhenOrderIsUnique()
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
            x.Order = defaultStep;
        });
        Context.Add(existing);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = defaultStep * 2;
        });

        // Act
        await service.AddGroupAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        results[1].Order.Should().Be(defaultStep * 2);
    }

    /// <summary>
    /// Коллизия Order → redistribution в диапазоне
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldRedistribute_WhenOrderCollision()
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
            x.Order = 1000;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 2000;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = 1500;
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
    }

    /// <summary>
    /// Диапазон слишком мал → расширение и redistribution
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldExpandRange_WhenGapTooSmall()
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
            x.Order = 1;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 2;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment3.Id;
            x.Order = 2;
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
    }

    /// <summary>
    /// Order = 0 → автоматически в конец
    /// </summary>
    [Fact]
    public async Task AddGroupAssignment_ShouldAssignDefault_WhenOrderZero()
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
            x.Order = defaultStep;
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
        results[1].Order.Should().Be(defaultStep * 2);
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
            x.Order = defaultStep * 2;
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

        var newStartDate = DateTime.UtcNow;
        var newEndDate = DateTime.UtcNow.AddDays(7);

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
    /// Уникальный NewOrder → прямая установка
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldWork_WhenNoCollision()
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

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga.Id;
            x.NewOrder = defaultStep * 3;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var result = await Context.Set<GroupAssignment>().FirstAsync(x => x.Id == ga.Id, CancellationToken.None);
        result.Order.Should().Be(defaultStep * 3);
    }

    /// <summary>
    /// Коллизия → redistribution
    /// </summary>
    [Fact]
    public async Task MoveAssignment_ShouldRedistribute_WhenCollision()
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
            x.Order = 1000;
        });
        var ga2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Order = 2000;
        });
        Context.AddRange(ga1, ga2);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentMoveModel>(x =>
        {
            x.Id = ga1.Id;
            x.NewOrder = 2000;
        });

        // Act
        await service.MoveAssignment(model, CancellationToken.None);

        // Assert
        var results = await Context.Set<GroupAssignment>()
            .Where(x => x.GroupId == group.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(CancellationToken.None);
        results.Should().HaveCount(2);
        var orders = results.Select(x => x.Order).ToList();
        orders.Should().BeInAscendingOrder();
        orders.Distinct().Should().HaveCount(2);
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
}
