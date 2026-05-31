using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы запуска задания в группе
/// </summary>
public class StartAssignmentFormViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Незапущенные задания группы
    /// </summary>
    public IReadOnlyCollection<AvailableAssignmentViewModel> AvailableAssignments { get; set; } = [];

    /// <summary>
    /// Доступные верификаторы
    /// </summary>
    public List<VerifierViewModel> AvailableVerifiers { get; set; } = [];

    /// <summary>
    /// Модель формы запуска
    /// </summary>
    public GroupAssignmentStartViewModel StartModel { get; set; } = new();

    /// <summary>
    /// Идентификатор предвыбранного задания (для перехода из контекстного меню)
    /// </summary>
    public int? SelectedGroupAssignmentId { get; set; }
}
