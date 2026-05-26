using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="GroupAssignment"/>
/// </summary>
public interface IGroupAssignmentReadRepository
{
    /// <summary>
    /// Получить все задания группы, отсортированные по Order
    /// </summary>
    Task<IReadOnlyCollection<GroupAssignment>> GetByGroupIdAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получить доступные задания (не входящие в группу)
    /// </summary>
    Task<IReadOnlyCollection<AvailableAssignmentData>> GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получить данные конкретного задания группы
    /// </summary>
    Task<GroupAssignment?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получить незапущенные назначения заданий группы
    /// </summary>
    Task<IReadOnlyCollection<NotStartedGroupAssignmentData>> GetNotStartedByGroupIdAsync(int groupId, CancellationToken cancellationToken);
}
