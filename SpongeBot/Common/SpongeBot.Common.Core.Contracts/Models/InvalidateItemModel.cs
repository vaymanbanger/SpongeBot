namespace NgSoftware.SpongeBot.Common.Core.Contracts.Models;

/// <summary>
/// Модель инвалидации запросов
/// </summary>
/// <param name="Field">Имя инвалидного поля</param>
/// <param name="Message">Сообщение инвалидации</param>
public record InvalidateItemModel(string Field, string Message);
