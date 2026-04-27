using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с группами
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// Возвращает список активных <see cref="GroupModelWithLearnersCount"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupModelWithLearnersCount>> GetAllActiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает список архивных <see cref="GroupModelWithLearnersCount"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupModelWithLearnersCount>> GetAllArchiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает <see cref="GroupModel"/> по идентификатору
    /// </summary>
    Task<GroupModel> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает <see cref="GroupModel"/> по идентификатору среди активных и архивных групп
    /// </summary>
    Task<GroupModel> GetWithArchiveByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Восстанавливает архивную <see cref="GroupModel"/> по идентификатору
    /// </summary>
    Task<GroupModel> RestoreArchiveAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет новый <see cref="GroupModel"/>
    /// </summary>
    Task<GroupModel> CreateAsync(GroupCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Редактирует существующий <see cref="GroupModel"/>
    /// </summary>
    Task<GroupModel> UpdateAsync(GroupModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет существующий <see cref="GroupModel"/>
    /// </summary>
    Task DeleteAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает ведомость группы по идентификатору группы
    /// </summary>
    Task<GradeSheetModel> GetGradeSheetByGroupIdAsync(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает ведомость группы по внешнему идентификатору группы
    /// </summary>
    Task<GradeSheetModel> GetGradeSheetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает ведомость группы по идентификатору группы с названием
    /// </summary>
    Task<GradeSheetModel> GetGradeSheetByGroupIdAsync(int groupId, string groupName, CancellationToken cancellationToken);
}
