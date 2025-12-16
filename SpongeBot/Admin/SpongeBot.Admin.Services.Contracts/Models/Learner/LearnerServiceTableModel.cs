namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель студента сервисного слоя
/// </summary>
/// <remarks>Используется только для отображения пользователю</remarks>
public class LearnerServiceTableModel : LearnerModelWithId
{
    /// <summary>
    /// Дата удаления, если студент был удален
    /// </summary>
    public DateTimeOffset? DeletedAt { get; set; }
}
