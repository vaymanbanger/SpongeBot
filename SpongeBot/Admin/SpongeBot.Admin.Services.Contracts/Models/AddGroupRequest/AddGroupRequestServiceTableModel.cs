namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Сервисная модель запроса на создание группы с полями, нужными для отображения списком
/// </summary>
public class AddGroupRequestServiceTableModel : AddGroupRequestBaseModel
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
