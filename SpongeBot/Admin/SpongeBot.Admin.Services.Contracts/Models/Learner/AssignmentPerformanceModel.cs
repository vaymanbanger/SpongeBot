namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель успеваемости по заданию
/// </summary>
public class AssignmentPerformanceModel
{
    /// <summary>
    /// Идентификатор назначения группы
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string AssignmentName { get; set; } = string.Empty;

    /// <summary>
    /// Дата начала
    /// </summary>
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// Дата окончания
    /// </summary>
    public DateTimeOffset? EndDate { get; set; }

    /// <summary>
    /// Тип оценки
    /// </summary>
    public string RateType { get; set; } = string.Empty;

    /// <summary>
    /// Текущая оценка
    /// </summary>
    public int? CurrentRate { get; set; }

    /// <summary>
    /// Верификаторы
    /// </summary>
    public List<VerifierWithStateModel> Verifiers { get; set; } = new();
}
