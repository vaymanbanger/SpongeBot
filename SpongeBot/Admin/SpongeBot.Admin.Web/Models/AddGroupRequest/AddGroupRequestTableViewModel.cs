namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Модель представления запроса на создание группы с полями, нужными для отображения списком
/// </summary>
public class AddGroupRequestTableViewModel : AddGroupRequestBaseViewModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Количество студентов
    /// </summary>
    public int LearnersCount { get; set; }
}
