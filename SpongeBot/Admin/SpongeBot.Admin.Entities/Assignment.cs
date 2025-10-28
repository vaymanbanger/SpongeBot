using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Задание
/// </summary>
public class Assignment : IEntityWithId, IEntitySoftDeleted
{
    /// <inheritdoc/>
    public int Id { get; set; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Изображение, связанное с заданием
    /// </summary>
    public byte[]? Picture { get; set; }

    /// <summary>
    /// Количество дней, для выполнения
    /// </summary>
    public int WorkDays { get; set; }

    /// <summary>
    /// Специфичный для Telegram текст описания
    /// </summary>
    public string TelegramPresenter { get; set; } = string.Empty;

    /// <summary>
    /// Список требований к заданию
    /// </summary>
    public string Checklist { get; set; } = string.Empty;

    /// <inheritdoc cref="IEntitySoftDeleted"/>
    public DateTimeOffset? DeletedAt { get; set; }
}
