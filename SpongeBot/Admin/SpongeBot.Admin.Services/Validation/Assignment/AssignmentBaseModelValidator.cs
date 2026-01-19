using FluentValidation;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Assignment;

/// <summary>
/// Базовый класс валидатора для моделей-наследников <see cref="AssignmentCreateModel"/>
/// </summary>
/// <remarks>
/// Используется модель на создание (вместо Base-модели), потому что только она и её наследник нуждается в валидации
/// </remarks>
public class AssignmentBaseModelValidator<T> : AbstractValidator<T>
    where T : AssignmentCreateModel
{
    /// <summary>
    /// Базовые правила валидации для моделей запросов на создание группы
    /// </summary>
    protected AssignmentBaseModelValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(EntityConstants.MediumLength)
            .WithMessage($"Название задания должно быть не длиннее {EntityConstants.MediumLength} символов")
            .NotEmpty()
            .WithMessage("Название задания обязательно для заполнения");

        RuleFor(x => x.Description)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"Описание задания должно быть не длиннее {EntityConstants.LongLength} символов");

        RuleFor(x => x.Checklist)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"Список требований к заданию должно быть не длиннее {EntityConstants.LongLength} символов");

        RuleFor(x => x.Checklist)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"Специфичный для Telegram текст описания должно быть не длиннее {EntityConstants.LongLength} символов");

        RuleFor(x => x.TelegramPresenter)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"Специфичный для Telegram текст описания должно быть не длиннее {EntityConstants.LongLength} символов");

        RuleFor(x => x.Icon)
            .MaximumLength(EntityConstants.IconLength)
            .WithMessage($"Иконка задания должен быть не длиннее {EntityConstants.IconLength} символов");
    }
}
