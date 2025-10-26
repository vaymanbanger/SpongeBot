using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий чтения сущности <see cref="Group"/>
/// </summary>
public interface IGroupReadRepository
{
    /// <summary>
    /// Получает коллекцию <see cref="Group"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllAsync(CancellationToken cancellationToken);
}
