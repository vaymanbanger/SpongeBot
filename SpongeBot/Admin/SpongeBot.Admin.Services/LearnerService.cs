using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="ILearnerService" />
public class LearnerService(
    ILearnerReadRepository learnerReadRepository,
    ILearnerWriteRepository learnerWriteRepository,
    IGroupReadRepository groupReadRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : ILearnerService, IAdminServicesAnchor
{
    async Task<IReadOnlyCollection<LearnerServiceTableModel>> ILearnerService.GetAll(int id, LearnerModelFilter filter, CancellationToken cancellationToken)
    {
        var mappedFilter = mapper.Map<LearnerFilter>(filter);
        var learners = await learnerReadRepository.GetAll(id, mappedFilter, cancellationToken);

        return mapper.Map<IReadOnlyCollection<LearnerServiceTableModel>>(learners);
    }

    async Task<LearnerServiceTableModel> ILearnerService.Create(GroupLearnerCreateModel model, CancellationToken cancellationToken)
    {
        _ = await groupReadRepository.GetByIdAsync(model.GroupId, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException($"Группа с идентификатором {model.GroupId} не найдена"));

        var entity = mapper.Map<Learner>(model);
        learnerWriteRepository.Add(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<LearnerServiceTableModel>(entity);
    }

    async Task<LearnerServiceTableModel> ILearnerService.Update(LearnerModelWithId model, CancellationToken cancellationToken)
    {
        _ = await learnerReadRepository.GetById(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException(NotFoundMessage(model.Id)));

        var entity = mapper.Map<Learner>(model);
        learnerWriteRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<LearnerServiceTableModel>(entity);
    }

    async Task ILearnerService.Delete(int id, CancellationToken cancellationToken)
    {
        var existing = await learnerReadRepository.GetById(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException(NotFoundMessage(id)));
        learnerWriteRepository.Delete(existing!);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task ILearnerService.Recover(int id, CancellationToken cancellationToken)
    {
        var found = await learnerReadRepository.GetById(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException(NotFoundMessage(id)));

        found!.DeletedAt = null;
        learnerWriteRepository.Update(found);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string NotFoundMessage(int id) => $"Студент с id={id} не найден";
}
