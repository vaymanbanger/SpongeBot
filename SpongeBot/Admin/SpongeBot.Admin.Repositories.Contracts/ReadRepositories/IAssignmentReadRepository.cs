using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Репозиторий на чтение <see cref="Assignment"/>
/// </summary>
public interface IAssignmentReadRepository
{
    /// <summary>
    /// Получить всех
    /// </summary>
    Task<IReadOnlyCollection<AssignmentTableModel>> GetAll(AssignmentFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// Поиск по индентификатору
    /// </summary>
    Task<Assignment?> GetById(int id, CancellationToken cancellationToken);


    /// <summary>
    /// Проверяет уникальность названия задания
    /// </summary>
    Task<bool> IsNameBusyAsync(string name, int id, CancellationToken cancellationToken);

    /// <summary>
    /// Получить данные назначений заданий группы для ведомости, отсортированных по Order
    /// </summary>
    Task<IReadOnlyCollection<GroupAssignmentData>> GetGroupAssignmentsDataAsync(int groupId, CancellationToken cancellationToken);
}
