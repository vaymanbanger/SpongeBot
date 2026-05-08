using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="AssignmentResult"/>
/// </summary>
public interface IAssignmentResultReadRepository
{
    /// <summary>
    /// Получить результат задания по идентификаторам назначения и обучающегося
    /// </summary>
    Task<AssignmentResult?> GetByGroupAssignmentIdAndLearnerIdAsync(int groupAssignmentId, int learnerId, CancellationToken cancellationToken);
}
