using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;

/// <summary>
/// Валидация <see cref="GroupAssignmentEditModel"/>
/// </summary>
public class GroupAssignmentEditModelValidator : AbstractValidator<GroupAssignmentEditModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentEditModelValidator"/>
    /// </summary>
    public GroupAssignmentEditModelValidator(IGroupAssignmentReadRepository groupAssignmentReadRepository)
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Идентификатор задания группы должен быть больше нуля")
            .MustAsync(async (id, ct) =>
                await groupAssignmentReadRepository.GetByIdAsync(id, ct) is not null)
            .WithMessage("Задание группы не найдено");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Цвет обязателен для заполнения")
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("Цвет должен быть в формате HEX (#RRGGBB)")
            .MaximumLength(7).WithMessage("Цвет должен быть не длиннее 7 символов");

        RuleFor(x => x.RateType)
            .IsInEnum().WithMessage("Некорректный тип оценки");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
            .WithMessage("Дата начала должна быть раньше или равна дате окончания");
    }
}
