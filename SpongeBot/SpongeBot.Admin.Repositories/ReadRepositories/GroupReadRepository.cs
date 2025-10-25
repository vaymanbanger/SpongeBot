using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IGroupReadRepository"/>
public class GroupReadRepository : IGroupReadRepository, IAdminRepositoriesAnchor
{
    private readonly IReader reader;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupReadRepository"/>
    /// </summary>
    public GroupReadRepository(IReader reader)
    {
        this.reader = reader;
    }

    Task<IReadOnlyCollection<Group>> IGroupReadRepository.GetAllAsync(CancellationToken cancellationToken)
        => reader.Read<Group>()
            .ToReadOnlyCollectionAsync(cancellationToken);
}
