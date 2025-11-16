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
public class LearnerService(
    ILearnerReadRepository learnerReadRepository,
    ILearnerWriteRepository learnerWriteRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : ILearnerService, IAdminServicesAnchor
{
    async Task<LearnerModelsPage> ILearnerService.GetAll(LearnersPagedRequestModel request, CancellationToken cancellationToken)
    {
        var mappedRequest = mapper.Map<LearnersPagedRequest>(request);
        var learners = await learnerReadRepository.GetAll(mappedRequest, cancellationToken);

        return mapper.Map<LearnerModelsPage>(learners);
    }

    async Task<LearnerServiceTableModel> ILearnerService.Create(GroupLearnerCreateModel model, CancellationToken cancellationToken)
    {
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

    private static string NotFoundMessage(int id) => $"Студент с id={id} не найден";
}
