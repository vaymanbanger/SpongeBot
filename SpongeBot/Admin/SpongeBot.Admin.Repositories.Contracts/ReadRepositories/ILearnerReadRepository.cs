using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="Learner"/>
/// </summary>
public interface ILearnerReadRepository
{
    /// <summary>
    /// Получить всех студентов
    /// </summary>
    Task<IReadOnlyCollection<Learner>> GetAll(int id, LearnerFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// Найти студента по идентификатору
    /// </summary>
    Task<Learner?> GetById(int id, CancellationToken cancellationToken);
}
