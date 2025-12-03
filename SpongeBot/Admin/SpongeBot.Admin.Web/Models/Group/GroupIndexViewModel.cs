using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель для отображения в индексе
/// </summary>
public class GroupIndexViewModel
{
    /// <summary>
    /// Модель группы
    /// </summary>
    public IReadOnlyCollection<GroupViewModel> GroupViewModels { get; set; } = new List<GroupViewModel>();

    /// <summary>
    /// Модель создания группы
    /// </summary>
    public GroupCreateViewModel GroupCreateViewModel { get; set; } = new();

    /// <summary>
    /// Сервисная модель запроса на создание группы с полями, нужными для отображения списком
    /// </summary>
    public IReadOnlyCollection<AddGroupRequestTableViewModel> AddGroupRequestTableViewModel { get; set; } =
        new List<AddGroupRequestTableViewModel>();
}
