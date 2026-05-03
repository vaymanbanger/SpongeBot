using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;

/// <summary>
/// Валидация <see cref="GroupAssignmentCreateModel"/>
/// </summary>
public class GroupAssignmentCreateModelValidator : AbstractValidator<GroupAssignmentCreateModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentCreateModelValidator"/>
    /// </summary>
    public GroupAssignmentCreateModelValidator(
        IGroupReadRepository groupReadRepository,
        IAssignmentReadRepository assignmentReadRepository,
        IGroupAssignmentReadRepository groupAssignmentReadRepository)
    {
        RuleFor(x => x.GroupId)
            .GreaterThan(0).WithMessage("Идентификатор группы должен быть больше нуля")
            .MustAsync(async (groupId, ct) =>
                await groupReadRepository.GetByIdAsync(groupId, ct) is not null)
            .WithMessage("Группа не найдена");

        RuleFor(x => x.AssignmentId)
            .GreaterThan(0).WithMessage("Идентификатор задания должен быть больше нуля")
            .MustAsync(async (assignmentId, ct) =>
                await assignmentReadRepository.GetById(assignmentId, ct) is not null)
            .WithMessage("Задание не найдено")
            .MustAsync(async (model, assignmentId, ct) =>
            {
                var existing = await groupAssignmentReadRepository.GetByGroupIdAsync(model.GroupId, ct);
                return existing.All(x => x.AssignmentId != assignmentId);
            })
            .WithMessage("Задание уже добавлено в группу");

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
