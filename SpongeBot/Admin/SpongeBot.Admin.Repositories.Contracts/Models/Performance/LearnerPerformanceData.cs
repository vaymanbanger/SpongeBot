namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Performance;

/// <summary>
/// Данные об успеваемости ученика
/// </summary>
public class LearnerPerformanceData
{
    /// <summary>
    /// Идентификатор ученика
    /// </summary>
    public int LearnerId { get; set; }

    /// <summary>
    /// Фамилия
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Имя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Отчество
    /// </summary>
    public string? Patronymic { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;
}