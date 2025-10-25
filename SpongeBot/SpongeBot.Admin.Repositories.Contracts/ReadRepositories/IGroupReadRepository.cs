using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий чтения сущности <see cref="Group"/>
/// </summary>
public interface IGroupReadRepository
{
    /// <summary>
    /// Получает коллекцию <see cref="Group"/>
    /// </summary>
    Task<IReadOnlyCollection<Group>> GetAllAsync(CancellationToken cancellationToken);
}
