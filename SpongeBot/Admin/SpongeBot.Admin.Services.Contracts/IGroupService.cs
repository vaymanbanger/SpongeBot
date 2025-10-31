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
}
