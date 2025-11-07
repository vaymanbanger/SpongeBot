using AutoMapper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IGroupService" />
public class GroupService : IGroupService, IAdminServicesAnchor
{
    private readonly IMapper mapper;
    private readonly IGroupReadRepository groupReadRepository;
    private readonly IGroupWriteRepository groupWriteRepository;
    private readonly IUnitOfWork unitOfWork;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupService"/>
    /// </summary>
    public GroupService(IGroupReadRepository groupReadRepository,
        IMapper mapper,
        IGroupWriteRepository groupWriteRepository,
        IUnitOfWork unitOfWork)
    {
        this.groupReadRepository = groupReadRepository;
        this.mapper = mapper;
        this.groupWriteRepository = groupWriteRepository;
        this.unitOfWork = unitOfWork;
    }

    async Task<IReadOnlyCollection<GroupModel>> IGroupService.GetAllActiveAsync(CancellationToken cancellationToken)
    {
        var groups = await groupReadRepository.GetAllActiveAsync(cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupModel>>(groups);
    }

    async Task<IReadOnlyCollection<GroupModel>> IGroupService.GetAllArchiveAsync(CancellationToken cancellationToken)
    {
        var groups = await groupReadRepository.GetAllArchiveAsync(cancellationToken);
        return mapper.Map<IReadOnlyCollection<GroupModel>>(groups);
    }

    async Task<GroupModel> IGroupService.GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await groupReadRepository.GetByIdAsync(id, cancellationToken);
        return mapper.Map<GroupModel>(result);
    }

    async Task<GroupModel> IGroupService.CreateAsync(GroupCreateModel model, CancellationToken cancellationToken)
    {
        var result = new Group
        {
            Name = model.Name,
            Description = model.Description,
            TelegramChatId = model.TelegramChatId,
            Learners = model.LearnersIds.Select(x => new Learner { Id = x }).ToList()
        };

        groupWriteRepository.Add(result);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var groupModel = mapper.Map<GroupModel>(result);
        return groupModel;
    }

    Task<GroupModel> IGroupService.UpdateAsync(int id, GroupCreateModel model, CancellationToken cancellationToken)
    {

    }

    Task<GroupModel> IGroupService.DeleteAsync(int id, CancellationToken cancellationToken) => throw new NotImplementedException();
}
