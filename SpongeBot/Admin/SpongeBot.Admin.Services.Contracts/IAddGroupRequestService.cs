using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис запросов на добавление групп
/// </summary>
public interface IAddGroupRequestService
{
    /// <summary>
    /// Получить все запросы на добавление групп
    /// </summary>
    Task<IReadOnlyCollection<AddGroupRequestServiceTableModel>> GetAll(AddGroupRequestModelFilter request, CancellationToken cancellationToken);

    /// <summary>
    /// Получить запрос на добавление группы по идентификатору
    /// </summary>
    Task<AddGroupRequestModel?> GetById(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Создать запрос на добавление группы
    /// </summary>
    Task<AddGroupRequestModel> Create(CreateAddGroupRequestModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Обновить запрос на добавление группы
    /// </summary>
    Task<AddGroupRequestModel> Update(AddGroupRequestModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Принять запрос на добавление группы
    /// </summary>
    Task<GroupModel> Accept(AddGroupRequestModelForAccept model, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить запрос на добавление группы
    /// </summary>
    Task Delete(int id, CancellationToken cancellationToken);
}
