namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Модель создания запроса на добавление группы
/// </summary>
public class CreateAddGroupRequestModel : AddGroupRequestBaseModel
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
