using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис управления назначениями заданий в группы
/// </summary>
public interface IGroupAssignmentService
{
    /// <summary>
    /// Добавить задание в группу
    /// </summary>
    Task AddGroupAssignment(GroupAssignmentCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Редактировать задание группы
    /// </summary>
    Task EditGroupAssignment(GroupAssignmentEditModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Переместить задание по ведомости
    /// </summary>
    Task MoveAssignment(GroupAssignmentMoveModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить задание из группы (мягкое удаление)
    /// </summary>
    Task DeleteGroupAssignment(int groupAssignmentId, CancellationToken cancellationToken);
}
