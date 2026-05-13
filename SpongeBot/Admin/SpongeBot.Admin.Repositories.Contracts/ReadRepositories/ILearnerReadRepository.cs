using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Performance;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий чтения сущности <see cref="Learner"/>
/// </summary>
public interface ILearnerReadRepository
{
    /// <summary>
    /// Получает коллекцию <see cref="Learner"/> по id группы
    /// </summary>
    Task<IReadOnlyCollection<Learner>> GetAllByGroupIdAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получает <see cref="Learner"/> по идентификатору
    /// </summary>
    Task<Learner?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получает список учеников группы с результатами заданий, отсортированных по ФИО
    /// </summary>
    Task<IReadOnlyCollection<LearnerWithResultsData>> GetLearnersWithResultsAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получает данные об успеваемости ученика
    /// </summary>
    Task<LearnerPerformanceData?> GetPerformanceDataAsync(int learnerId, int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получает список заданий с результатами для ученика
    /// </summary>
    Task<IReadOnlyCollection<AssignmentPerformanceData>> GetAssignmentsPerformanceDataAsync(int learnerId, int groupId,
        CancellationToken cancellationToken);
}
