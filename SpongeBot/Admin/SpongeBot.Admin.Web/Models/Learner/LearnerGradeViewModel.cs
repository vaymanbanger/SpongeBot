using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель ученика с оценками для ведомости
/// </summary>
public class LearnerGradeViewModel
{
    /// <summary>
    /// Идентификатор ученика
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Имя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Отчество
    /// </summary>
    public string? Patronymic { get; set; }

    /// <summary>
    /// Результаты по заданиям (ключ - идентификатор задания, значение - оценка)
    /// </summary>
    public Dictionary<int, int?> AssignmentResults { get; set; } = new();

    /// <summary>
    /// Результаты верификации по заданиям (ключ - идентификатор задания, значение - оценка верификации)
    /// </summary>
    public Dictionary<int, VerifierRate?> VerifierRates { get; set; } = new();
}
