using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="ILearnerService" />
public sealed class LearnerService : ILearnerService, IAdminServicesAnchor
{
    private readonly IMapper mapper;
    private readonly ILearnerReadRepository learnerReadRepository;
    private readonly ILearnerWriteRepository learnerWriteRepository;
    private readonly IGroupReadRepository groupReadRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IGroupAssignmentReadRepository groupAssignmentReadRepository;
    private readonly IAssignmentResultReadRepository assignmentResultReadRepository;
    private readonly IAssignmentResultWriteRepository assignmentResultWriteRepository;
    private readonly IEnumerable<IVerifier> verifiers;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerService"/>
    /// </summary>
    public LearnerService(ILearnerReadRepository learnerReadRepository,
        IMapper mapper,
        ILearnerWriteRepository learnerWriteRepository,
        IGroupReadRepository groupReadRepository,
        IUnitOfWork unitOfWork,
        IGroupAssignmentReadRepository groupAssignmentReadRepository,
        IAssignmentResultReadRepository assignmentResultReadRepository,
        IAssignmentResultWriteRepository assignmentResultWriteRepository,
        IEnumerable<IVerifier> verifiers)
    {
        this.learnerReadRepository = learnerReadRepository;
        this.mapper = mapper;
        this.learnerWriteRepository = learnerWriteRepository;
        this.groupReadRepository = groupReadRepository;
        this.unitOfWork = unitOfWork;
        this.groupAssignmentReadRepository = groupAssignmentReadRepository;
        this.assignmentResultReadRepository = assignmentResultReadRepository;
        this.assignmentResultWriteRepository = assignmentResultWriteRepository;
        this.verifiers = verifiers;
    }

    async Task<IReadOnlyCollection<GroupMember>> ILearnerService.GetAllByGroupIdAsync(int groupId, CancellationToken cancellationToken)
    {
        var learners = await learnerReadRepository.GetAllByGroupIdAsync(groupId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupMember>>(learners);
    }

    async Task<GroupMember> ILearnerService.GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Learner>(id));
        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.CreateAsync(LearnerCreateModel model, CancellationToken cancellationToken)
    {
        _ = await groupReadRepository.GetByIdAsync(model.GroupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Group>(model.GroupId));

        var learner = mapper.Map<Learner>(model);
        learnerWriteRepository.Add(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.UpdateAsync(LearnerEditModel model, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Learner>(model.Id));

        learner.FirstName = model.FirstName;
        learner.LastName = model.LastName;
        learner.Patronymic = model.Patronymic;

        learnerWriteRepository.Update(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }

    async Task ILearnerService.DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Learner>(id));

        learnerWriteRepository.Delete(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task ILearnerService.RecoverAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Learner>(id));

        learner.DeletedAt = null;

        learnerWriteRepository.Update(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task ILearnerService.SetRateAsync(int groupAssignmentId, int learnerId, int rate, CancellationToken cancellationToken)
    {
        var groupAssignment = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<GroupAssignment>(groupAssignmentId));

        var normalizedRate = groupAssignment.RateType switch
        {
            RateType.Binary => rate > 2 ? 5 : 2,
            RateType.FivePointScale => rate is >= 1 and <= 5
                ? rate
                : throw new SpongeBotValidationException(
                    [new InvalidateItemModel("Rate", "Оценка должна быть от 1 до 5 для пятибалльной шкалы")]),
            _ => throw new ArgumentOutOfRangeException(nameof(groupAssignment.RateType), groupAssignment.RateType, "Неизвестный тип оценивания")
        };

        var result = await assignmentResultReadRepository.GetByGroupAssignmentIdAndLearnerIdAsync(
            groupAssignmentId, learnerId, cancellationToken);

        if (result == null)
        {
            result = new AssignmentResult
            {
                GroupAssignmentId = groupAssignmentId,
                LearnerId = learnerId,
                Rate = normalizedRate
            };
            assignmentResultWriteRepository.Add(result);
        }
        else
        {
            result.Rate = normalizedRate;
            assignmentResultWriteRepository.Update(result);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task<LearnerPerformanceModel> ILearnerService.GetPerformanceAsync(
        int learnerId, int groupId, CancellationToken cancellationToken)
    {
        var learnerData = await learnerReadRepository.GetPerformanceDataAsync(learnerId, groupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundByIdException<Learner>(learnerId));

        var assignmentsData = await learnerReadRepository.GetAssignmentsPerformanceDataAsync(learnerId, groupId,
            cancellationToken);

        var verifierDict = verifiers.ToDictionary(v => v.Id);

        var assignments = assignmentsData.Select(ad =>
        {
            var verifiersWithState = ad.VerifierIds
                .Where(vid => verifierDict.ContainsKey(vid))
                .Select(vid => verifierDict[vid])
                .Select(v => new VerifierWithStateModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    Icon = v.Icon,
                    VerificationState = GetVerifierState(ad.VerificationState, v.Id),
                    Color = GetColorForState(GetVerifierState(ad.VerificationState, v.Id))
                }).ToList();

            return new AssignmentPerformanceModel
            {
                GroupAssignmentId = ad.GroupAssignmentId,
                AssignmentName = ad.AssignmentName,
                StartDate = ad.StartDate,
                EndDate = ad.EndDate,
                RateType = ad.RateType,
                CurrentRate = ad.CurrentRate,
                Verifiers = verifiersWithState
            };
        }).ToList();

        return new LearnerPerformanceModel
        {
            LearnerName = $"{learnerData.LastName} {learnerData.FirstName} {learnerData.Patronymic}".Trim(),
            GroupId = groupId,
            GroupName = learnerData.GroupName,
            Assignments = assignments
        };
    }

    private static string GetVerifierState(string? verificationState, Guid verifierId)
    {
        if (string.IsNullOrEmpty(verificationState))
        {
            return "Неизвестно";
        }

        var states = verificationState.Split(';', StringSplitOptions.RemoveEmptyEntries);
        foreach (var state in states)
        {
            var parts = state.Split(':');
            if (parts.Length == 2 && Guid.TryParse(parts[0], out var id) && id == verifierId)
            {
                return parts[1];
            }
        }

        return "Неизвестно";
    }

    private static string GetColorForState(string state)
    {
        return state switch
        {
            "Выполнен" => "green",
            "Не пройден" => "red",
            "В процессе" => "yellow",
            _ => "gray"
        };
    }
}
