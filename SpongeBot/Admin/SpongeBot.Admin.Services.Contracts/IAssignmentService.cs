using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис для работы с задачами
/// </summary>
public interface IAssignmentService
{
    /// <summary>
    /// Получить все задания
    /// </summary>
    Task<IReadOnlyCollection<AssignmentServiceTableModel>> GetAll(AssignmentFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// Получить задание по идентификатору
    /// </summary>
    Task<AssignmentModel?> GetById(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Создать новое задание
    /// </summary>
    Task<AssignmentModel> Create(AssignmentCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Обновить существующее задание
    /// </summary>
    Task<AssignmentModel> Update(AssignmentModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить задание
    /// </summary>
    Task Delete(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Восстановить архивное задание
    /// </summary>
    Task<AssignmentModel> Recover(int id, CancellationToken cancellationToken);
}
