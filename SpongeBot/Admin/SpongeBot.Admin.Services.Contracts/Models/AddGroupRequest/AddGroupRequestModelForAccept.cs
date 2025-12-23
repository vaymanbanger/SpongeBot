using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Полная модель запроса на добавление группы
/// </summary>
/// <remarks>Используется для принятия запроса в группу</remarks>
public class AddGroupRequestModelForAccept : AddGroupRequestBaseModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификаторы <see cref="Learner"/>
    /// </summary>
    public ICollection<LearnerCreateModel> Learners { get; set; } = new List<LearnerCreateModel>();

    /// <summary>
    /// Идентификатор чата в телеграме
    /// </summary>
    public long TelegramChatId { get; set; }
}
