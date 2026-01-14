using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IAssignmentService"/>
public class AssignmentService : IAssignmentService, IAdminServicesAnchor
{
    private readonly IAssignmentReadRepository assignmentReadRepository;
    private readonly IAssignmentWriteRepository assignmentWriteRepository;
    private readonly IMapper mapper;
    private readonly IUnitOfWork unitOfWork;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentService"/>
    /// </summary>
    public AssignmentService(IAssignmentReadRepository assignmentReadRepository,
        IAssignmentWriteRepository assignmentWriteRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        this.assignmentReadRepository = assignmentReadRepository;
        this.assignmentWriteRepository = assignmentWriteRepository;
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    async Task<IReadOnlyCollection<AssignmentServiceTableModel>> IAssignmentService.GetAll(AssignmentModelFilter request,
        CancellationToken cancellationToken)
    {
        var filter = mapper.Map<AssignmentFilter>(request);
        var requests = await assignmentReadRepository.GetAll(filter, cancellationToken);
        return mapper.Map<IReadOnlyCollection<AssignmentServiceTableModel>>(requests);
    }

    async Task<AssignmentModel?> IAssignmentService.GetById(int id, CancellationToken cancellationToken)
    {
        var request = await assignmentReadRepository.GetById(id, cancellationToken);
        return mapper.Map<AssignmentModel>(request);
    }

    async Task<AssignmentModel> IAssignmentService.Create(AssignmentCreateModel model, CancellationToken cancellationToken)
    {
        var request = mapper.Map<Assignment>(model);
        assignmentWriteRepository.Add(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AssignmentModel>(request);
    }

    async Task<AssignmentModel> IAssignmentService.Update(AssignmentModel model, CancellationToken cancellationToken)
    {
        _ = await assignmentReadRepository.GetById(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException(NotFoundMessage(model.Id)));

        var request = mapper.Map<Assignment>(model);
        assignmentWriteRepository.Update(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AssignmentModel>(request);
    }

    async Task IAssignmentService.Delete(int id, CancellationToken cancellationToken)
    {
        var request = await assignmentReadRepository.GetById(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException(NotFoundMessage(id)));

        assignmentWriteRepository.Delete(request!);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    async Task<AssignmentModel> IAssignmentService.Recover(int id, CancellationToken cancellationToken)
    {
        var request = await assignmentReadRepository.GetById(id, cancellationToken)
        .OrThrowIfNull(() => new SpongeBotNotFoundException(NotFoundMessage(id)));
        request!.DeletedAt = null;

        assignmentWriteRepository.Update(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AssignmentModel>(request);
    }

    private static string NotFoundMessage(int id) => $"Задания c id={id} не найдено";
}
