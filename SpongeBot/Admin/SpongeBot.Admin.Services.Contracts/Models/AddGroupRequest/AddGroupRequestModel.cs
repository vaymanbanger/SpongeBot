namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Полная модель запроса на добавление группы
/// </summary>
/// <remarks>Используется для обновления и для отображения полных данных</remarks>
public class AddGroupRequestModel : CreateAddGroupRequestModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
}
