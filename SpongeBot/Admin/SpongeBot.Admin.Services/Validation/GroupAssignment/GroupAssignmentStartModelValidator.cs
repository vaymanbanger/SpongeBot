using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;

/// <summary>
/// Валидация <see cref="GroupAssignmentStartModel"/>
/// </summary>
public class GroupAssignmentStartModelValidator : AbstractValidator<GroupAssignmentStartModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentStartModelValidator"/>
    /// </summary>
    public GroupAssignmentStartModelValidator(IGroupAssignmentReadRepository groupAssignmentReadRepository)
    {
        RuleFor(x => x.GroupAssignmentId)
            .GreaterThan(0).WithMessage("Идентификатор задания группы должен быть больше нуля")
            .MustAsync(async (groupAssignmentId, ct) =>
            {
                var entity = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, ct);
                return entity is not null && entity.StartDate == null;
            })
            .WithMessage("Задание группы не найдено или уже запущено");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate)
            .WithMessage("Дата начала должна быть раньше или равна дате окончания");
    }
}
