using FluentValidation;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Learners;

/// <summary>
/// Валидация <see cref="BaseLearnerModel"/>
/// </summary>
public class BaseLearnerModelValidator<TModel> : AbstractValidator<TModel>
where TModel : BaseLearnerModel
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="BaseLearnerModelValidator{TModel}"/>
    /// </summary>
    public BaseLearnerModelValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя не должно быть пустым")
            .MaximumLength(EntityConstants.ShortLength).WithMessage($"Имя не должно превышать {EntityConstants.ShortLength} символов");
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия не должна быть пустой")
            .MaximumLength(EntityConstants.ShortLength).WithMessage($"Фамилия не должна превышать {EntityConstants.ShortLength} символов");
        RuleFor(x => x.Patronymic)
            .Must(x =>
            {
                if (string.IsNullOrWhiteSpace(x))
                {
                    return true;
                }
                return x.Length <= EntityConstants.ShortLength;
            }).WithMessage($"Отчество не должно превышать {EntityConstants.ShortLength} символов");
    }
}
