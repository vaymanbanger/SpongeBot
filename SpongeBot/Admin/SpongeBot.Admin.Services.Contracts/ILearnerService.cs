using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис для работы со студентами групп
/// </summary>
public interface ILearnerService
{
    /// <summary>
    /// Получить всех студентов группы
    /// </summary>
    Task<IReadOnlyCollection<LearnerServiceTableModel>> GetAll(int id, LearnerModelFilter filter, CancellationToken cancellationToken);

    /// <summary>
    /// Добавить студента в группу
    /// </summary>
    Task<LearnerServiceTableModel> Create(GroupLearnerCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Обновить информацию о студенте
    /// </summary>
    Task<LearnerServiceTableModel> Update(LearnerModelWithId model, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить студента
    /// </summary>
    Task Delete(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Восстановить удалённого студента
    /// </summary>
    Task Recover(int id, CancellationToken cancellationToken);
}
