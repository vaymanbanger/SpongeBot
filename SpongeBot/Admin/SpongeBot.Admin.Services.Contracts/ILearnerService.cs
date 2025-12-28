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
    Task<GroupMember> DeleteAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Восстанавливает <see cref="GroupMember"/> по идентификатору
    /// </summary>
    Task<GroupMember> RecoveryAsync(int id, CancellationToken cancellationToken);
}
