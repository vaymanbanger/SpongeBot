using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий чтения сущности <see cref="Group"/>
/// </summary>
public interface IGroupReadRepository
{
    /// <summary>
    /// Получает коллекцию активных <see cref="GroupWithLearnersCount"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllActiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Получает коллекцию архивных <see cref="GroupWithLearnersCount"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllArchiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Получает <see cref="Group"/> по идентификатору
    /// </summary>
    Task<GroupWithLearners?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получает <see cref="Group"/> по идентификатору среди активных и архивных групп
    /// </summary>
    Task<GroupWithLearners?> GetByIdWithDeletedAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получает коллекцию <see cref="GroupWithLearners"/> по имени группы, или фамилии
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearners>> GetByGroupNameOrSurnameAsync(string name, CancellationToken cancellationToken);

    /// <summary>
    /// Получает <see cref="Group"/> по названию группы
    /// </summary>
    Task<GroupWithLearners?> GetByNameAsync(string name, CancellationToken cancellationToken);

    /// <summary>
    /// Получает идентификатор группы по внешнему идентификатору
    /// </summary>
    Task<int?> GetIdByExternalIdAsync(Guid externalId, CancellationToken cancellationToken);
}
