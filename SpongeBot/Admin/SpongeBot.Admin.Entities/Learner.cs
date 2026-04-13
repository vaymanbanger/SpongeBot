using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Ученик
/// </summary>
public class Learner : BaseAuditEntity
{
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
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Навигационное свойство: группа, к которой принадлежит ученик.
    /// </summary>
    public Group? Group { get; set; }

    /// <summary>
    /// Навигационное свойство: результаты выполнения заданий
    /// </summary>
    public ICollection<AssignmentResult> AssignmentResults { get; set; } = new List<AssignmentResult>();
}
