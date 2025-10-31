using AutoMapper;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IGroupService" />
public class GroupService : IGroupService, IAdminServicesAnchor
{
    private readonly IMapper mapper;
    private readonly IGroupReadRepository groupReadRepository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupService"/>
    /// </summary>
    public GroupService(IGroupReadRepository groupReadRepository, IMapper mapper)
    {
        this.groupReadRepository = groupReadRepository;
        this.mapper = mapper;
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
}
