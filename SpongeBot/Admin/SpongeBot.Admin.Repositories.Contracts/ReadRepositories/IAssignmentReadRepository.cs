using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="Assignment"/>
/// </summary>
public interface IAssignmentReadRepository
{
    /// <summary>
    /// Получить всех
    /// </summary>
    Task<IReadOnlyCollection<AssignmentTableModel>> GetAll(CancellationToken cancellationToken);

    /// <summary>
    /// Поиск по индентификатору
    /// </summary>
    Task<Assignment?> GetById(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получить список по имени и статусу
    /// </summary>
    Task<IReadOnlyCollection<AssignmentTableModel>> GetByNameAndStatus(AssignmentFilter filter, CancellationToken cancellationToken);
}
