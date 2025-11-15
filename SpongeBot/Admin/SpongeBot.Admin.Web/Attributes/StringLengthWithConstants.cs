using System.ComponentModel.DataAnnotations;

namespace NgSoftware.SpongeBot.Admin.Web.Attributes;

/// <summary>
/// Атрибут для указания максимальной длины символов, допустимая в поле
/// </summary>
public class StringLengthWithConstants : StringLengthAttribute
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="StringLengthWithConstants"/>
    /// </summary>
    public StringLengthWithConstants(int maximumLength)
        : base(maximumLength)
    {
        ErrorMessage = $"Поле не должно превышать {maximumLength} символов";
    }
}
