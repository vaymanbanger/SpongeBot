using NgSoftware.SpongeBot.Common.Core.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
/// <summary>
/// Ошибки валидации
/// </summary>
public class SpongeBobValidationException : SpongeBobException
{
    /// <summary>
    /// Ошибки
    /// </summary>
    public IEnumerable<InvalidateItemModel> Errors { get; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBobValidationException"/>
    /// </summary>
    public SpongeBobValidationException(ICollection<InvalidateItemModel> errors)
        : base (string.Join('\n', errors.Select(x => $"{x.Field}: {x.Message}")))
    {
        Errors = errors;
    }
}
