using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Validation;

/// <summary>
/// Валидация <see cref="GroupCreateModel"/>
/// </summary>
public class GroupCreateModelValidator : AbstractValidator<GroupCreateModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupCreateModelValidator"/>
    /// </summary>
    public GroupCreateModelValidator(IGroupReadRepository groupReadRepository)
    {
        RuleFor(x => x.Name)
            .MustAsync(async (x, ct) =>
            {
                var found = await groupReadRepository.GetByGroupNameOrSurnameAsync(x, ct);
                return !found.Any();
            }).WithMessage("Наименованиие группы уже занято")
            .NotEmpty().WithMessage("Наименование группы не может быть пустым")
            .MaximumLength(EntityConstants.MediumLength)
            .WithMessage($"У наименования должно быть меньше {EntityConstants.MediumLength} символов");

        RuleFor(x => x.Description)
            .MaximumLength(EntityConstants.LongLength)
            .WithMessage($"У описания должно быть меньше {EntityConstants.LongLength} символов");

        RuleFor(x => x.Learners)
            .Must(x => x.All(y => string.IsNullOrWhiteSpace(y.FirstName)
                                  && string.IsNullOrWhiteSpace(y.LastName)))
            .WithMessage("Список учащихся должен содержать по одному ФИО на строку. В ФИО должны быть хотя бы имя и фамилия");
    }
}
