using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IGroupService" />
public class GroupService : IGroupService, IAdminServicesAnchor
{
    private readonly IGroupReadRepository groupReadRepository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupService"/>
    /// </summary>
    public GroupService(IGroupReadRepository groupReadRepository)
    {
        this.groupReadRepository = groupReadRepository;
    }

    async Task<IReadOnlyCollection<GroupWithLearnersCount>> IGroupService.GetAllAsync(CancellationToken cancellationToken)
    {
        var groups = await groupReadRepository.GetAllAsync(cancellationToken);
        return groups;
    }
}
