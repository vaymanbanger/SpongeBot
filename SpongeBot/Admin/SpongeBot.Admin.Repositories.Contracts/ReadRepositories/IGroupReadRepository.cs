using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий чтения сущности <see cref="Group"/>
/// </summary>
public interface IGroupReadRepository
{
    /// <summary>
    /// Получает коллекцию <see cref="GroupWithLearnersCount"/> всех активных групп
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllActiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Получает коллекцию <see cref="GroupWithLearnersCount"/> всех архивных групп
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllArchiveAsync(CancellationToken cancellationToken);
}
