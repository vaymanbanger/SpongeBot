namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;

/// <summary>
/// Данные обучающегося с результатами заданий для ведомости
/// </summary>
public class LearnerWithResultsData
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
    /// Результаты выполнения заданий
    /// </summary>
    public IReadOnlyCollection<LearnerAssignmentResultData> Results { get; set; } = Array.Empty<LearnerAssignmentResultData>();
}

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
    public float Rate { get; set; }
}
