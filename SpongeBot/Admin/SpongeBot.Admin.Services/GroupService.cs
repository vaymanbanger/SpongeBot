using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IGroupService" />
public class GroupService : IGroupService, IAdminServicesAnchor
{
    private readonly IMapper mapper;
    private readonly IGroupReadRepository groupReadRepository;
    private readonly IGroupWriteRepository groupWriteRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILearnerWriteRepository learnerWriteRepository;
    private readonly IAssignmentReadRepository assignmentReadRepository;
    private readonly ILearnerReadRepository learnerReadRepository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupService"/>
    /// </summary>
    public GroupService(IGroupReadRepository groupReadRepository,
        IMapper mapper,
        IGroupWriteRepository groupWriteRepository,
        IUnitOfWork unitOfWork,
        ILearnerWriteRepository learnerWriteRepository,
        IAssignmentReadRepository assignmentReadRepository,
        ILearnerReadRepository learnerReadRepository)
    {
        this.groupReadRepository = groupReadRepository;
        this.mapper = mapper;
        this.groupWriteRepository = groupWriteRepository;
        this.unitOfWork = unitOfWork;
        this.learnerWriteRepository = learnerWriteRepository;
        this.assignmentReadRepository = assignmentReadRepository;
        this.learnerReadRepository = learnerReadRepository;
    }

    async Task<IReadOnlyCollection<GroupModelWithLearnersCount>> IGroupService.GetAllActiveAsync(CancellationToken cancellationToken)
    {
        var groups = await groupReadRepository.GetAllActiveAsync(cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupModelWithLearnersCount>>(groups);
    }

    async Task<IReadOnlyCollection<GroupModelWithLearnersCount>> IGroupService.GetAllArchiveAsync(CancellationToken cancellationToken)
    {
        var groups = await groupReadRepository.GetAllArchiveAsync(cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupModelWithLearnersCount>>(groups);
    }

    async Task<GroupModel> IGroupService.GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await groupReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {id}"));
        return mapper.Map<GroupModel>(result);
    }

    async Task<GroupModel> IGroupService.GetWithArchiveByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await groupReadRepository.GetByIdWithDeletedAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {id}"));
        return mapper.Map<GroupModel>(result);
    }

    async Task<GroupModel> IGroupService.RestoreArchiveAsync(int id, CancellationToken cancellationToken)
    {
        var result = await groupReadRepository.GetByIdWithDeletedAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {id}"));
        var group = mapper.Map<Group>(result);
        group.DeletedAt = null;

        groupWriteRepository.Update(group);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupModel>(group);
    }

    async Task<GroupModel> IGroupService.CreateAsync(GroupCreateModel model, CancellationToken cancellationToken)
    {
        var result = new Group
        {
            Name = model.Name,
            ExternalId = Guid.NewGuid(),
            Description = model.Description,
            TelegramChatId = model.TelegramChatId,
            Learners = model.Learners.Select(x => new Learner
            {
                FirstName = x.FirstName,
                LastName = x.LastName,
                Patronymic = x.Patronymic,
            }).ToList()
        };
        groupWriteRepository.Add(result);

        foreach (var learner in result.Learners)
        {
            learner.GroupId = result.Id;
            learnerWriteRepository.Add(learner);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var groupModel = mapper.Map<GroupModel>(result);
        return groupModel;
    }

    async Task<GroupModel> IGroupService.UpdateAsync(GroupModel model, CancellationToken cancellationToken)
    {
        var groupModel = await groupReadRepository.GetByIdWithDeletedAsync(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {model.Id}"));

        var existingGroup = await groupReadRepository.GetByNameAsync(model.Name, cancellationToken);
        if (existingGroup != null && existingGroup.Id != model.Id)
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(groupModel.Name), "Название группы уже занято")
            ]);
        }

        var group = mapper.Map<Group>(groupModel);
        group.Description = model.Description;
        group.TelegramChatId = model.TelegramChatId;
        group.Name = model.Name;

        groupWriteRepository.Update(group);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var result = mapper.Map<GroupModel>(group);
        return result;
    }

    async Task IGroupService.DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var groupModel = await groupReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {id}"));
        var group = mapper.Map<Group>(groupModel);

        groupWriteRepository.Delete(group);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task<GradeSheetModel> IGroupService.GetGradeSheetByGroupIdAsync(int groupId, string groupName, CancellationToken cancellationToken)
    {
        await groupReadRepository.GetByIdAsync(groupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {groupId}"));

        var groupAssignments = await assignmentReadRepository.GetGroupAssignmentsDataAsync(groupId, cancellationToken);
        var learners = await learnerReadRepository.GetLearnersWithResultsAsync(groupId, cancellationToken);

        return new GradeSheetModel
        {
            GroupName = groupName,
            Assignments = mapper.Map<List<AssignmentGradeModel>>(groupAssignments),
            Learners = mapper.Map<List<LearnerGradeModel>>(learners),
        };
    }

    async Task<GradeSheetModel> IGroupService.GetGradeSheetByGroupIdAsync(int groupId, CancellationToken cancellationToken)
    {
        await groupReadRepository.GetByIdAsync(groupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с идентификатором {groupId}"));

        var groupAssignments = await assignmentReadRepository.GetGroupAssignmentsDataAsync(groupId, cancellationToken);
        var learners = await learnerReadRepository.GetLearnersWithResultsAsync(groupId, cancellationToken);

        return new GradeSheetModel
        {
            Assignments = mapper.Map<List<AssignmentGradeModel>>(groupAssignments),
            Learners = mapper.Map<List<LearnerGradeModel>>(learners),
        };
    }

    async Task<GradeSheetModel> IGroupService.GetGradeSheetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken)
    {
        var group = await groupReadRepository.GetByExternalIdAsync(externalId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Не удалось найти группу с внешним идентификатором {externalId}"));

        return await ((IGroupService)this).GetGradeSheetByGroupIdAsync(group.Id, group.Name, cancellationToken);
    }
}
