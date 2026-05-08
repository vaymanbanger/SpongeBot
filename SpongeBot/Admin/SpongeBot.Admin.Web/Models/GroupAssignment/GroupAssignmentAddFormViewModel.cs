using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы добавления задания в группу
/// </summary>
public class GroupAssignmentAddFormViewModel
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
    /// Доступные задания для добавления
    /// </summary>
    public IReadOnlyCollection<AvailableAssignmentViewModel> AvailableAssignments { get; set; } = [];

    /// <summary>
    /// Задания группы (для позиционирования)
    /// </summary>
    public IReadOnlyCollection<GroupAssignmentViewModel> GroupAssignments { get; set; } = [];

    /// <summary>
    /// Модель формы создания
    /// </summary>
    public GroupAssignmentCreateViewModel CreateModel { get; set; } = new();

    /// <summary>Выбранное существующее задание группы для позиционирования</summary>
    public int? SelectedExistingAssignmentId { get; set; }

    /// <summary>Направление вставки относительно выбранного задания</summary>
    public InsertPosition InsertPosition { get; set; } = InsertPosition.After;

    /// <summary>Доступные верификаторы</summary>
    public List<VerifierViewModel> AvailableVerifiers { get; set; } = [];
}
