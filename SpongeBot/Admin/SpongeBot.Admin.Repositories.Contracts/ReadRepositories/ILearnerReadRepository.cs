using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Learners;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="Learner"/>
/// </summary>
public interface ILearnerReadRepository
{
    /// <summary>
    /// Получить всех студентов
    /// </summary>
    Task<LearnersPage> GetAll(LearnersPagedRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Найти студента по идентификатору
    /// </summary>
    Task<Learner?> GetById(int id, CancellationToken cancellationToken);
}
