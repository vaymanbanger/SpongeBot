using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;

/// <summary>
/// Модель обучающегося в ведомости группы
/// </summary>
public class LearnerGradeModel
{
    /// <summary>
    /// Идентификатор обучающегося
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
    /// Словарь результатов выполнения задания обучающимся
    /// Ключ — идентификатор назначения задания в группе, значение — оценка
    /// </summary>
    public Dictionary<int, int?> AssignmentResults { get; set; } = new();

    /// <summary>
    /// Словарь итоговых оценок верификации
    /// Ключ — идентификатор назначения задания в группе, значение — оценка верификации
    /// </summary>
    public Dictionary<int, VerifierRate?> VerifierRates { get; set; } = new();
}
