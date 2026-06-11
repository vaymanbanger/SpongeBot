using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Результат выполнения задания обучающимся
/// </summary>
public class AssignmentResult : BaseAuditEntity
{
    /// <summary>
    /// Идентификатор обучающегося
    /// </summary>
    public int LearnerId { get; set; }

    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Оценка
    /// </summary>
    public int? Rate { get; set; }

    /// <summary>
    /// Навигационное свойство: обучающийся
    /// </summary>
    public Learner? Learner { get; set; }

    /// <summary>
    /// Навигационное свойство: назначение задания в группе
    /// </summary>
    public GroupAssignment? GroupAssignment { get; set; }

    /// <summary>
    /// Состояние проверки репозитория ученика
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
