using NgSoftware.SpongeBot.Admin.Entities;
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
    /// Список верифаеров с состоянием
    /// </summary>
    public List<VerifierWithStateViewModel> Verifiers { get; set; } = new();
}
