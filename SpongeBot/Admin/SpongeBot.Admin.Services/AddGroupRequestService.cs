using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Common.Core;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IAddGroupRequestService" />
public class AddGroupRequestService : IAddGroupRequestService, IAdminServicesAnchor
{
    private readonly IAddGroupRequestReadRepository addGroupRequestReadRepository;
    private readonly IAddGroupRequestWriteRepository addGroupRequestWriteRepository;
    private readonly IMapper mapper;
    private readonly IUnitOfWork unitOfWork;
    private readonly IGroupWriteRepository groupWriteRepository;
    private readonly ILearnerWriteRepository learnerWriteRepository;
    private readonly IGroupReadRepository groupReadRepository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestService"/>
    /// </summary>
    public AddGroupRequestService(IAddGroupRequestReadRepository addGroupRequestReadRepository,
        IAddGroupRequestWriteRepository addGroupRequestWriteRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IGroupWriteRepository groupWriteRepository,
        ILearnerWriteRepository learnerWriteRepository,
        IGroupReadRepository groupReadRepository)
    {
        this.addGroupRequestReadRepository = addGroupRequestReadRepository;
        this.addGroupRequestWriteRepository = addGroupRequestWriteRepository;
        this.mapper = mapper;
        this.unitOfWork = unitOfWork;
        this.groupWriteRepository = groupWriteRepository;
        this.learnerWriteRepository = learnerWriteRepository;
        this.groupReadRepository = groupReadRepository;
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
        var existing = await addGroupRequestReadRepository.GetById(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException(NotFoundMessage(model.Id)));

        existing.Name = model.Name;
        existing.Description = model.Description;
        existing.TelegramChatId = model.TelegramChatId;
        var learners = model.Learners.Split('\n').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        existing.Learners = string.Join('\n', learners);
        existing.LearnersCount = learners.Count;

        addGroupRequestWriteRepository.Update(existing);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<AddGroupRequestModel>(existing);
    }

    async Task<GroupModel> IAddGroupRequestService.Accept(AddGroupRequestModelForAccept model, CancellationToken cancellationToken)
    {
        var request = await addGroupRequestReadRepository.GetById(model.Id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException(NotFoundMessage(model.Id)));

        var existing = await groupReadRepository.GetByNameAsync(model.Name, cancellationToken);
        if (existing != null)
        {
            throw new SpongeBotValidationException([
                new InvalidateItemModel(nameof(model.Name), "Название группы уже занято")
            ]);
        }

        var group = new Group
        {
            Name = model.Name,
            Description = model.Description,
            TelegramChatId = model.TelegramChatId,
            Learners = model.Learners.Select(x => new Learner
            {
                FirstName = x.FirstName,
                LastName = x.LastName,
                Patronymic = x.Patronymic
            }).ToList()
        };
        groupWriteRepository.Add(group);
        addGroupRequestWriteRepository.Delete(request);

        foreach (var learner in group.Learners)
        {
            learner.Group = group;
            learnerWriteRepository.Add(learner);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var groupModel = mapper.Map<GroupModel>(group);
        return groupModel;
    }

    async Task IAddGroupRequestService.Delete(int id, CancellationToken cancellationToken)
    {
        var request = await addGroupRequestReadRepository.GetById(id, cancellationToken)
            .OrThrowIfNull(() => new SpongeBotNotFoundException($"Запрос на создание группы c id={id} не найден"));

        addGroupRequestWriteRepository.Delete(request);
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
