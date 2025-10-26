using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с группами
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// Возвращает список <see cref="Group"/>
    /// </summary>
    Task<IReadOnlyCollection<Group>> GetAllAsync(CancellationToken cancellationToken);
}
