using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с заданиями в группе
/// </summary>
public interface IGroupAssignmentService
{
    /// <summary>
    /// Добавляет <see cref="AddGroupAssignmentRequest"/> в группу с автоматическим расчетом Order
    /// </summary>
    Task<GroupAssignmentData> AddAsync(AddGroupAssignmentRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Редактирует <see cref="EditGroupAssignmentRequest"/> группы, опционально перемещает
    /// </summary>
    Task<GroupAssignmentData> EditAsync(EditGroupAssignmentRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Перемещает <see cref="MoveGroupAssignmentRequest"/> в ведомости
    /// </summary>
    Task MoveAsync(MoveGroupAssignmentRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Мягко удаляет задание группы
    /// </summary>
    Task DeleteAsync(int groupAssignmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает список <see cref="GroupAssignmentData"/> группы, отсортированных по Order
    /// </summary>
    Task<IReadOnlyCollection<GroupAssignmentData>> GetByGroupIdAsync(int groupId, CancellationToken cancellationToken);
}
