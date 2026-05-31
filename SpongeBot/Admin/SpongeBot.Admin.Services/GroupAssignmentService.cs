using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IGroupAssignmentService"/>
public class GroupAssignmentService : IGroupAssignmentService, IAdminServicesAnchor
{
    private const int DefaultStep = 1_000_000;

    private readonly IGroupAssignmentReadRepository groupAssignmentReadRepository;
    private readonly IGroupAssignmentWriteRepository groupAssignmentWriteRepository;
    private readonly IGroupReadRepository groupReadRepository;
    private readonly IAssignmentReadRepository assignmentReadRepository;
    private readonly IMapper mapper;
    private readonly IUnitOfWork unitOfWork;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentService"/>
    /// </summary>
    public GroupAssignmentService(
        IGroupAssignmentReadRepository groupAssignmentReadRepository,
        IGroupAssignmentWriteRepository groupAssignmentWriteRepository,
        IGroupReadRepository groupReadRepository,
        IAssignmentReadRepository assignmentReadRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        this.groupAssignmentReadRepository = groupAssignmentReadRepository;
        this.groupAssignmentWriteRepository = groupAssignmentWriteRepository;
        this.groupReadRepository = groupReadRepository;
        this.assignmentReadRepository = assignmentReadRepository;
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    async Task IGroupAssignmentService.AddGroupAssignment(GroupAssignmentCreateModel model, CancellationToken cancellationToken)
    {
        _ = await groupReadRepository.GetByIdAsync(model.GroupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Group>(model.GroupId));

        _ = await assignmentReadRepository.GetById(model.AssignmentId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Assignment>(model.AssignmentId));

        var existingAssignments = await groupAssignmentReadRepository.GetByGroupIdAsync(model.GroupId, cancellationToken);
        if (existingAssignments.Any(x => x.AssignmentId == model.AssignmentId))
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(model.AssignmentId), "Задание уже добавлено в группу")
            ]);
        }

        var entity = mapper.Map<GroupAssignment>(model);
        ResolveInsertOrder(existingAssignments, model.Order, entity, groupAssignmentWriteRepository.Update);

        groupAssignmentWriteRepository.Add(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task IGroupAssignmentService.EditGroupAssignment(GroupAssignmentEditModel model, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(model.Id));

        entity.Color = model.Color;
        entity.RateType = model.RateType;
        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;

        groupAssignmentWriteRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task IGroupAssignmentService.MoveAssignment(GroupAssignmentMoveModel model, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(model.Id));

        var existingAssignments = await groupAssignmentReadRepository.GetByGroupIdAsync(entity.GroupId, cancellationToken);

        var withoutMoved = existingAssignments.Where(x => x.Id != entity.Id).ToList();
        ResolveInsertOrder(withoutMoved, model.NewOrder, entity, groupAssignmentWriteRepository.Update);

        groupAssignmentWriteRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task IGroupAssignmentService.DeleteGroupAssignment(int groupAssignmentId, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(groupAssignmentId));

        groupAssignmentWriteRepository.Delete(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task<IReadOnlyCollection<AvailableAssignmentModel>> IGroupAssignmentService.GetAvailableAssignmentsAsync(
        int groupId, CancellationToken cancellationToken)
    {
        var available = await groupAssignmentReadRepository.GetAvailableAssignmentsAsync(groupId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<AvailableAssignmentModel>>(available);
    }

    async Task<IReadOnlyCollection<GroupAssignmentModel>> IGroupAssignmentService.GetGroupAssignmentsAsync(
        int groupId, CancellationToken cancellationToken)
    {
        var assignments = await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken);
        return assignments.Select(x => new GroupAssignmentModel
        {
            Id = x.Id,
            Name = x.Assignment?.Name ?? string.Empty,
            Order = x.Order
        }).ToList();
    }

    async Task<GroupAssignmentEditModel?> IGroupAssignmentService.GetGroupAssignmentByIdAsync(
        int groupAssignmentId, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken);
        return entity is null ? null : mapper.Map<GroupAssignmentEditModel>(entity);
    }

    async Task IGroupAssignmentService.StartAssignmentAsync(GroupAssignmentStartModel model, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(model.GroupAssignmentId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(model.GroupAssignmentId));

        if (entity.StartDate != null)
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(model.GroupAssignmentId), "Задание уже запущено")
            ]);
        }

        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;

        groupAssignmentWriteRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task IGroupAssignmentService.StopAssignmentAsync(int groupAssignmentId, CancellationToken cancellationToken)
    {
        var entity = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(groupAssignmentId));

        if (!entity.StartDate.HasValue)
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(groupAssignmentId), "Задание не запущено")
            ]);
        }

        if (entity.EndDate.HasValue && entity.EndDate.Value < DateTimeOffset.UtcNow)
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(groupAssignmentId), "Нельзя отменить задание, срок выполнения которого истёк")
            ]);
        }

        entity.StartDate = null;
        entity.EndDate = null;

        groupAssignmentWriteRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task<IReadOnlyCollection<AvailableAssignmentModel>> IGroupAssignmentService.GetNotStartedGroupAssignmentsAsync(
        int groupId, CancellationToken cancellationToken)
    {
        var data = await groupAssignmentReadRepository.GetNotStartedByGroupIdAsync(groupId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<AvailableAssignmentModel>>(data);
    }

    private void ResolveInsertOrder(
        IReadOnlyCollection<GroupAssignment> existing,
        int leftOrder,
        GroupAssignment newEntity,
        Action<GroupAssignment> markModified)
    {
        var rightNeighbor = existing.FirstOrDefault(x => x.Order > leftOrder);

        var newOrder = rightNeighbor == null ?
            leftOrder + DefaultStep :
            (leftOrder + rightNeighbor.Order) / 2;

        if (newOrder == leftOrder)
        {
            Rebalance(existing, leftOrder, newEntity, markModified);
            return;
        }

        newEntity.Order = newOrder;
    }

    private void Rebalance(
        IReadOnlyCollection<GroupAssignment> existing,
        int leftOrder,
        GroupAssignment newEntity,
        Action<GroupAssignment> markModified)
    {
        var sorted = existing.OrderBy(x => x.Order).ToList();

        var insertIndex = sorted.FindIndex(x => x.Order > leftOrder);
        if (insertIndex < 0)
        {
            insertIndex = sorted.Count;
        }

        var combined = sorted.ToList();
        combined.Insert(insertIndex, newEntity);

        for (var i = 0; i < combined.Count; i++)
        {
            combined[i].Order = DefaultStep * (i + 1);
            if (combined[i] != newEntity)
            {
                markModified(combined[i]);
            }
        }
    }
}
