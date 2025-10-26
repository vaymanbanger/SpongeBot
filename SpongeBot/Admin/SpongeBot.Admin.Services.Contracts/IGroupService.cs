using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с группами
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// Возвращает список <see cref="Group"/>
    /// </summary>
    Task<IReadOnlyCollection<GroupWithLearnersCount>> GetAllAsync(CancellationToken cancellationToken);
}
