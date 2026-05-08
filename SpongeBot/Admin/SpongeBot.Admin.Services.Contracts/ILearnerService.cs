using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с учениками
/// </summary>
public interface ILearnerService
{
    /// <summary>
    /// Возвращает список <see cref="GroupMember"/> по идентификатору группы
    /// </summary>
    Task<IReadOnlyCollection<GroupMember>> GetAllByGroupIdAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает <see cref="GroupMember"/> по идентификатору
    /// </summary>
    Task<GroupMember> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет <see cref="GroupMember"/>
    /// </summary>
    Task<GroupMember> CreateAsync(LearnerCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Редактирует <see cref="GroupMember"/>
    /// </summary>
    Task<GroupMember> UpdateAsync(LearnerEditModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет <see cref="GroupMember"/> по идентификатору
    /// </summary>
    Task DeleteAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Восстанавливает <see cref="GroupMember"/> по идентификатору
    /// </summary>
    Task RecoverAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Устанавливает оценку с нормализацией под RateType
    /// </summary>
    Task SetRateAsync(int groupAssignmentId, int learnerId, int rate, CancellationToken cancellationToken);

    /// <summary>
    /// Получить данные о успеваемости обучающегося
    /// </summary>
    Task<LearnerPerformanceModel> GetPerformanceAsync(int learnerId, int groupId, CancellationToken cancellationToken);
}
