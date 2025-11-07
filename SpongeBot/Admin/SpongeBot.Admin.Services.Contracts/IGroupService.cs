using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с группами
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// Возвращает список активных <see cref="GroupModel"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupModel>> GetAllActiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает список архивных <see cref="GroupModel"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupModel>> GetAllArchiveAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает <see cref="GroupModel"/> по идентификатору
    /// </summary>
    Task<GroupModel> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет новый <see cref="GroupModel"/>
    /// </summary>
    Task<GroupModel> CreateAsync(GroupCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Редактирует существующий <see cref="GroupModel"/>
    /// </summary>
    Task<GroupModel> UpdateAsync(int id, GroupCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет существующий <see cref="GroupModel"/>
    /// </summary>
    Task<GroupModel> DeleteAsync(int id, CancellationToken cancellationToken);
}
