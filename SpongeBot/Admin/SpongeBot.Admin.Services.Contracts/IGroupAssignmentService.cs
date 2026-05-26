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

    /// <summary>
    /// Получить доступные задания для добавления в группу
    /// </summary>
    Task<IReadOnlyCollection<AvailableAssignmentModel>> GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получить все задания группы (для выпадающего списка позиционирования)
    /// </summary>
    Task<IReadOnlyCollection<GroupAssignmentModel>> GetGroupAssignmentsAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Получить задание группы по идентификатору для редактирования
    /// </summary>
    Task<GroupAssignmentEditModel?> GetGroupAssignmentByIdAsync(int groupAssignmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Запустить задание в группе
    /// </summary>
    Task StartAssignmentAsync(GroupAssignmentStartModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Отменить задание в группе
    /// </summary>
    Task StopAssignmentAsync(int groupAssignmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Получить незапущенные назначения заданий группы
    /// </summary>
    Task<IReadOnlyCollection<NotStartedGroupAssignmentModel>> GetNotStartedGroupAssignmentsAsync(int groupId, CancellationToken cancellationToken);
}
