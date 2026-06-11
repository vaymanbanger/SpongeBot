using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;

/// <summary>
/// Результат выполнения задания обучающимся
/// </summary>
public class LearnerAssignmentResultData
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Оценка
    /// </summary>
    public int? Rate { get; set; }

    /// <summary>
    /// Состояние проверки репозитория
    /// </summary>
    public string? VerificationState { get; set; }

    /// <summary>
    /// Время начала проверки
    /// </summary>
    public DateTimeOffset? VerificationStartTime { get; set; }

    /// <summary>
    /// Время окончания проверки
    /// </summary>
    public DateTimeOffset? VerificationEndTime { get; set; }

    /// <summary>
    /// Итоговая оценка верификации
    /// </summary>
    public VerifierRate? VerifierRate { get; set; }
}
