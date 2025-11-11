using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="AddGroupRequest"/>
/// </summary>
public interface IAddGroupRequestReadRepository
{
    /// <summary>
    /// Получить всех
    /// </summary>
    Task<IReadOnlyCollection<AddGroupRequestTableModel>> GetAll(CancellationToken cancellationToken);

    /// <summary>
    /// Поиск по названию группы
    /// </summary>
    Task<IReadOnlyCollection<AddGroupRequestTableModel>> GetByName(string name, CancellationToken cancellationToken);

    /// <summary>
    /// Поиск по индентификатору
    /// </summary>
    Task<AddGroupRequest?> GetById(int id, CancellationToken cancellationToken);
}
