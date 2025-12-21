using FluentValidation;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.AddGroupRequest;

/// <summary>
/// Базовый класс валидатора для моделей-наследников <see cref="CreateAddGroupRequestModel"/>
/// </summary>
/// <remarks>
/// Используется модель на создание (вместо Base-модели), потому что только она и её наследник нуждается в валидации
/// </remarks>
public abstract class AddGroupRequestBaseModelValidator<T> : AbstractValidator<T>
    where T : CreateAddGroupRequestModel
{
    /// <summary>
    /// Базовые правила валидации для моделей запросов на создание группы
    /// </summary>
    protected AddGroupRequestBaseModelValidator()
    {
        RuleFor(x => x.Learners)
            .Must(x => string.IsNullOrEmpty(x) ||
                       x.Split(["\r\n", "\r", "\n"], StringSplitOptions.RemoveEmptyEntries)
                           .All(line =>
                           {
                               var parts = line.Split();
                               return parts.Length is 2 or 3;
                           }))
            .WithMessage("Список учащихся должен содержать по одному ФИО на строку. В ФИО должны быть хотя бы имя и фамилия");

        RuleFor(x => x.Name)
            .MaximumLength(EntityConstants.ShortLength)
            .WithMessage($"Название группы должно быть не длиннее {EntityConstants.ShortLength} символов")
            .NotEmpty()
            .WithMessage("Название группы обязательно для заполнения");

        RuleFor(x => x.Description)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"Описание группы должно быть не длиннее {EntityConstants.LongLength} символов");
    }
}
