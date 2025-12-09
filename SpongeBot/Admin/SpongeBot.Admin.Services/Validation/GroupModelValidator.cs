using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Validation;

/// <summary>
/// Валидатор для <see cref="GroupModel"/>, когда она используется для редактирования
/// </summary>
public class GroupModelValidator : AbstractValidator<GroupModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupModelValidator"/>
    /// </summary>
    public GroupModelValidator()
    {
        // Проверка, что название не занято, либо занято запросом, который сейчас и редактируют
        RuleFor(x => x.Name)
            .MaximumLength(EntityConstants.ShortLength)
            .WithMessage($"Название группы должно быть не длиннее {EntityConstants.ShortLength} символов")
            .NotEmpty()
            .WithMessage("Название группы обязательно для заполнения");

        RuleFor(x => x.Description)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"У описания должно быть меньше {EntityConstants.LongLength} символов");
    }
}
