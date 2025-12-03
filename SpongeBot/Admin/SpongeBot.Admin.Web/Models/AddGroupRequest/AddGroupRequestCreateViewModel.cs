namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Модель представления создания запроса на добавление группы
/// </summary>
public class AddGroupRequestCreateViewModel : AddGroupRequestBaseViewModel
{
    /// <summary>
    /// Список студентов
    /// </summary>
    public string Learners { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор чата в телеграме
    /// </summary>
    public long TelegramChatId { get; set; }
}
