using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IAddGroupRequestService" />
public class AddGroupRequestService : IAddGroupRequestService, IAdminServicesAnchor
{
    private readonly IAddGroupRequestReadRepository addGroupRequestReadRepository;
    private readonly IAddGroupRequestWriteRepository addGroupRequestWriteRepository;
    private readonly IMapper mapper;
    private readonly IUnitOfWork unitOfWork;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestService"/>
    /// </summary>
    public AddGroupRequestService(IAddGroupRequestReadRepository addGroupRequestReadRepository,
        IAddGroupRequestWriteRepository addGroupRequestWriteRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        this.addGroupRequestReadRepository = addGroupRequestReadRepository;
        this.addGroupRequestWriteRepository = addGroupRequestWriteRepository;
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
    }

    async Task<IReadOnlyCollection<AddGroupRequestServiceTableModel>> IAddGroupRequestService.GetAll(AddGroupRequestModelFilter request,
        CancellationToken cancellationToken)
    {
        var filter = mapper.Map<AddGroupRequestFilter>(request);
        var requests = await addGroupRequestReadRepository.GetAll(filter, cancellationToken);
        return mapper.Map<IReadOnlyCollection<AddGroupRequestServiceTableModel>>(requests);
    }

    async Task<AddGroupRequestModel?> IAddGroupRequestService.GetById(int id, CancellationToken cancellationToken)
    {
        var request = await addGroupRequestReadRepository.GetById(id, cancellationToken);
        return mapper.Map<AddGroupRequestModel>(request);
    }

    async Task<AddGroupRequestModel> IAddGroupRequestService.Create(CreateAddGroupRequestModel model, CancellationToken cancellationToken)
    {
        var request = MapUpdateRequest(model);
        addGroupRequestWriteRepository.Add(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AddGroupRequestModel>(request);
    }

    async Task<AddGroupRequestModel> IAddGroupRequestService.Update(AddGroupRequestModel model, CancellationToken cancellationToken)
    {
        _ = await addGroupRequestReadRepository.GetById(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException(NotFoundMessage(model.Id)));
        var request = MapUpdateRequest(model);
        addGroupRequestWriteRepository.Update(request);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AddGroupRequestModel>(request);
    }

    async Task IAddGroupRequestService.Delete(int id, CancellationToken cancellationToken)
    {
        var request = await addGroupRequestReadRepository.GetById(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBobNotFoundException($"Запрос на создание группы c id={id} не найден"));

        addGroupRequestWriteRepository.Delete(request!);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string NotFoundMessage(int id) => $"Запрос на создание группы c id={id} не найден";

    private AddGroupRequest MapUpdateRequest<T>(T request)
        where T : CreateAddGroupRequestModel
    {
        var mapped = mapper.Map<AddGroupRequest>(request);
        var learners = mapped.Learners.Split('\n').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        mapped.Learners = string.Join('\n', learners);
        mapped.LearnersCount = learners.Count;

        return mapped;
    }
}
