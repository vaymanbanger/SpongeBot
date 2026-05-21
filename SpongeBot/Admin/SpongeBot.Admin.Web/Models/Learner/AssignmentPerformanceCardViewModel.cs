using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель карточки производительности задания
/// </summary>
public class AssignmentPerformanceCardViewModel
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
    /// Список верифаеров с состоянием
    /// </summary>
    public List<VerifierWithStateViewModel> Verifiers { get; set; } = new();
}
