using NgSoftware.SpongeBot.Common.Core.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Ошибки валидации
/// </summary>
public class SpongeBotValidationException : SpongeBotException
{
    /// <summary>
    /// Ошибки
    /// </summary>
    public IEnumerable<InvalidateItemModel> Errors { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotValidationException"/>
    /// </summary>
    public SpongeBotValidationException(ICollection<InvalidateItemModel> errors)
        : base(string.Join('\n', errors.Select(x => $"{x.Field}: {x.Message}")))
    {
        Errors = errors;
    }
}
