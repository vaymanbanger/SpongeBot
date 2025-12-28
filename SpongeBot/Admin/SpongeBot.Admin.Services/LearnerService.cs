using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Common.Core;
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

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerService"/>
    /// </summary>
    public LearnerService(ILearnerReadRepository learnerReadRepository,
        IMapper mapper,
        ILearnerWriteRepository learnerWriteRepository,
        IGroupReadRepository groupReadRepository,
        IUnitOfWork unitOfWork)
    {
        this.learnerReadRepository = learnerReadRepository;
        this.mapper = mapper;
        this.learnerWriteRepository = learnerWriteRepository;
        this.groupReadRepository = groupReadRepository;
        this.unitOfWork = unitOfWork;
    }

    async Task<IReadOnlyCollection<GroupMember>> ILearnerService.GetAllByGroupIdAsync(int groupId, CancellationToken cancellationToken)
    {
        var learners = await learnerReadRepository.GetAllByGroupIdAsync(groupId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupMember>>(learners);
    }

    async Task<GroupMember> ILearnerService.GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundByIdException<Learner>(id));
        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.CreateAsync(LearnerCreateModel model, CancellationToken cancellationToken)
    {
        _ = await groupReadRepository.GetByIdAsync(model.GroupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundByIdException<Group>(model.GroupId));

        var learner = new Learner
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Patronymic = model.Patronymic,
            GroupId = model.GroupId,
        };
        learnerWriteRepository.Add(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.UpdateAsync(LearnerEditModel model, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundByIdException<Learner>(model.Id));

        learner!.FirstName = model.FirstName;
        learner.LastName = model.LastName;
        learner.Patronymic = model.Patronymic;

        learnerWriteRepository.Update(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundByIdException<Learner>(id));

        learnerWriteRepository.Delete(learner!);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }

    async Task<GroupMember> ILearnerService.RecoveryAsync(int id, CancellationToken cancellationToken)
    {
        var learner = await learnerReadRepository.GetByIdAsync(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundByIdException<Learner>(id));

        learner!.DeletedAt = null;

        learnerWriteRepository.Update(learner);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<GroupMember>(learner);
    }
}
