namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Полная модель запроса на добавление группы
/// </summary>
/// <remarks>Используется для обновления и для отображения полных данных</remarks>
public class AddGroupRequestViewModel : AddGroupRequestCreateViewModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
}
