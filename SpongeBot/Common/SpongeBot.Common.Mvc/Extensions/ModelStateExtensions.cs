using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace NgSoftware.SpongeBot.Common.Mvc.Extensions;

/// <summary>
/// Методы расширения для <see cref="ModelStateDictionary"/>
/// </summary>
public static class ModelStateExtensions
{
    /// <summary>
    /// Добавление ошибок с сервера
    /// </summary>
    public static void AddServerErrors(this ModelStateDictionary modelState, IEnumerable<ValidationFailure> errors)
    {
        foreach (var error in errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
    }
}
