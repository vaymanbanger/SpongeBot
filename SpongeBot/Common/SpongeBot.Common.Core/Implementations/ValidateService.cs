using FluentValidation;
using FluentValidation.Results;
using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Common.Core.Implementations;

/// <summary>
/// Сервис валидации
/// </summary>
public abstract class ValidateService : IValidateService
{
    private readonly Dictionary<Type, IValidator> validators = new();

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ValidateService"/>
    /// </summary>
    protected ValidateService(IEnumerable<IValidator> validators)
    {
        foreach (var validator in validators)
        {
            var validatorType = validator.GetType();
            var modelType = validatorType.BaseType?.GenericTypeArguments.FirstOrDefault();

            if (modelType is null)
            {
                throw new InvalidOperationException($"Был зарегистрирован неверный тип валидатора: {validator}");
            }

            this.validators[modelType] = validator;
        }
    }

    /// <inheritdoc cref="IValidateService.ValidateAsync{TModel}"/>
    public async Task ValidateAsync<TModel>(TModel model, CancellationToken cancellationToken)
        where TModel : class
    {
        var modelType = model.GetType();
        if (!validators.TryGetValue(modelType, out var validator))
        {
            throw new InvalidOperationException($"Не найден валидатор для {modelType}");
        }

        var context = new ValidationContext<TModel>(model);
        var validationResult = await validator.ValidateAsync(context, cancellationToken);
        if (!validationResult.IsValid)
        {
            await ErrorsHandle(validationResult.Errors);
        }
    }

    /// <summary>
    /// Обработка ошибок валидации
    /// </summary>
    protected abstract Task ErrorsHandle(IEnumerable<ValidationFailure> validationFailures);
}
