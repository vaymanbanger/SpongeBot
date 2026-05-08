using NgSoftware.SpongeBot.Admin.Entities;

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
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Текущая оценка
    /// </summary>
    public int? CurrentRate { get; set; }

    /// <summary>
    /// Верификаторы
    /// </summary>
    public List<VerifierWithStateModel> Verifiers { get; set; } = new();
}
