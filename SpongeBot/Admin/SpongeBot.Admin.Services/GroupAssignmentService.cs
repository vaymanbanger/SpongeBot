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
    private const int MinGap = 10;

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

        var finalOrder = model.Order > 0
            ? await ResolveOrder(model.GroupId, model.Order, cancellationToken)
            : await GetDefaultOrder(model.GroupId, cancellationToken);

        var entity = mapper.Map<GroupAssignment>(model);
        entity.Order = finalOrder;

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

        var finalOrder = await ResolveOrder(entity.GroupId, model.NewOrder, cancellationToken);
        entity.Order = finalOrder;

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

    private async Task<int> ResolveOrder(int groupId, int desiredOrder, CancellationToken cancellationToken)
    {
        var items = await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken);

        if (items.All(x => x.Order != desiredOrder))
        {
            return desiredOrder;
        }

        var prevOrder = items
            .Where(x => x.Order < desiredOrder)
            .Select(x => (int?)x.Order)
            .LastOrDefault() ?? 0;

        var nextOrder = items
            .Where(x => x.Order > desiredOrder)
            .Select(x => (int?)x.Order)
            .FirstOrDefault();

        if (nextOrder == null)
        {
            nextOrder = prevOrder + DefaultStep * (items.Count + 1);
        }

        var rangeItems = items.Where(x => x.Order >= prevOrder && x.Order <= nextOrder.Value).ToList();
        var totalWithNew = rangeItems.Count + 1;
        var step = (nextOrder.Value - prevOrder) / totalWithNew;

        if (step < MinGap)
        {
            var expandedPrev = items
                .Where(x => x.Order < prevOrder)
                .Select(x => (int?)x.Order)
                .LastOrDefault() ?? 0;

            var expandedNext = items
                .Where(x => x.Order > nextOrder.Value)
                .Select(x => (int?)x.Order)
                .FirstOrDefault();

            if (expandedNext == null)
            {
                expandedNext = expandedPrev + DefaultStep * (items.Count + 2);
            }

            rangeItems = items.Where(x => x.Order >= expandedPrev && x.Order <= expandedNext.Value).ToList();
            totalWithNew = rangeItems.Count + 1;
            step = (expandedNext.Value - expandedPrev) / totalWithNew;
            prevOrder = expandedPrev;
            nextOrder = expandedNext;
        }

        var newOrder = prevOrder;
        for (var i = 0; i < rangeItems.Count; i++)
        {
            newOrder += step;
            rangeItems[i].Order = newOrder;
        }

        newOrder += step;
        return newOrder;
    }

    private async Task<int> GetDefaultOrder(int groupId, CancellationToken cancellationToken)
    {
        var items = await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken);

        return items.Count == 0
            ? DefaultStep
            : items.Max(x => x.Order) + DefaultStep;
    }
}
