using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services
{
    /// <summary>
    /// Сервис для работы с заданиями групп
    /// </summary>
    public class GroupAssignmentService : IGroupAssignmentService, IAdminServicesAnchor
    {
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

        private async Task<int> CalculateNewOrderAsync(int groupId, int? relativeGroupAssignmentId, InsertDirection? direction, CancellationToken cancellationToken)
        {
            var assignments = (await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken))
                .OrderBy(a => a.Order)
                .ToList();

            if (!assignments.Any())
            {
                return 1_000_000;
            }

            if (!relativeGroupAssignmentId.HasValue || !direction.HasValue)
            {
                return assignments.Last().Order + 1_000_000;
            }

            var relativeEntity = await groupAssignmentReadRepository.GetByIdAsync(relativeGroupAssignmentId.Value, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти задание группы {relativeGroupAssignmentId.Value}"));
            if (relativeEntity.GroupId != groupId)
            {
                throw new SpongeBotValidationException([new InvalidateItemModel("RelativeGroupAssignmentId",
                    $"Задание группы {relativeGroupAssignmentId.Value} не принадлежит группе {groupId}")
                ]);
            }

            var relativeOrder = relativeEntity.Order;

            if (direction == InsertDirection.Before)
            {
                var prev = assignments.LastOrDefault(a => a.Order < relativeOrder);
                return prev == null ? relativeOrder / 2 : (prev.Order + relativeOrder) / 2;
            }

            var next = assignments.FirstOrDefault(a => a.Order > relativeOrder);
            return next == null ? relativeOrder + 1_000_000 : (relativeOrder + next.Order) / 2;
        }

        async Task<GroupAssignmentData> IGroupAssignmentService.AddAsync(AddGroupAssignmentRequest request, CancellationToken cancellationToken)
        {
            await groupReadRepository.GetByIdAsync(request.GroupId, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Group with id {request.GroupId} not found"));
            await assignmentReadRepository.GetById(request.AssignmentId, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Assignment with id {request.AssignmentId} not found"));

            var order = await CalculateNewOrderAsync(request.GroupId, request.RelativeGroupAssignmentId, request.Direction, cancellationToken);

            var groupAssignment = mapper.Map<GroupAssignment>(request);
            groupAssignment.Order = order;

            groupAssignmentWriteRepository.Add(groupAssignment);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<GroupAssignmentData>(groupAssignment);
        }

        async Task<GroupAssignmentData> IGroupAssignmentService.EditAsync(EditGroupAssignmentRequest request, CancellationToken cancellationToken)
        {
            var groupAssignment = await groupAssignmentReadRepository.GetByIdAsync(request.GroupAssignmentId, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Задание группы с идентификатором {request.GroupAssignmentId} не найден"));

            mapper.Map(request, groupAssignment);

            if (request is { RelativeGroupAssignmentId: not null, Direction: not null })
            {
                var newOrder = await CalculateNewOrderAsync(groupAssignment.GroupId, request.RelativeGroupAssignmentId,
                    request.Direction, cancellationToken);
                groupAssignment.Order = newOrder;
            }

            groupAssignmentWriteRepository.Update(groupAssignment);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<GroupAssignmentData>(groupAssignment);
        }

        async Task IGroupAssignmentService.MoveAsync(MoveGroupAssignmentRequest request, CancellationToken cancellationToken)
        {
            var groupAssignment = await groupAssignmentReadRepository.GetByIdAsync(request.GroupAssignmentId, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Group assignment with id {request.GroupAssignmentId} not found"));

            var newOrder = await CalculateNewOrderAsync(groupAssignment.GroupId, request.RelativeGroupAssignmentId, request.Direction, cancellationToken);
            groupAssignment.Order = newOrder;

            groupAssignmentWriteRepository.Update(groupAssignment);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        async Task IGroupAssignmentService.DeleteAsync(int groupAssignmentId, CancellationToken cancellationToken)
        {
            var groupAssignment = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken)
                .OrThrowIfNull(() => new SpongeBotNotFoundException($"Group assignment with id {groupAssignmentId} not found"));

            groupAssignmentWriteRepository.Delete(groupAssignment);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        async Task<IReadOnlyCollection<GroupAssignmentData>> IGroupAssignmentService.GetByGroupIdAsync(int groupId, CancellationToken cancellationToken)
        {
            var assignments = await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken);
            return mapper.Map<IReadOnlyCollection<GroupAssignmentData>>(assignments);
        }
    }
}
