using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Performance;

/// <summary>
/// Данные о задании для успеваемости
/// </summary>
public class AssignmentPerformanceData
{
    /// <summary>
    /// Идентификатор назначения задания в группе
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
    public RateType RateType { get; set; }

    /// <summary>
    /// Текущая оценка
    /// </summary>
    public int? CurrentRate { get; set; }

    /// <summary>
    /// Состояние верификации
    /// </summary>
    public string? VerificationState { get; set; }

    /// <summary>
    /// Идентификаторы верифаеров
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = new();
}