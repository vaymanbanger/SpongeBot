using FluentValidation.Results;

namespace NgSoftware.SpongeBot.Common.Core.Contracts;

/// <summary>
/// Сервис валидации
/// </summary>
public interface IValidateService
{
    /// <summary>
    /// Валидация модели
    /// </summary>
    Task<ValidationResult> ValidateAsync<TModel>(TModel model, CancellationToken cancellationToken)
        where TModel : class;
}
