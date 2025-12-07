using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

namespace NgSoftware.SpongeBot.Admin.Services.Validation;

/// <summary>
/// Валидатор для <see cref="GroupModel"/>, когда она используется для редактирования
/// </summary>
public class GroupModelValidator : AbstractValidator<GroupModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupModelValidator"/>
    /// </summary>
    public GroupModelValidator(IGroupReadRepository groupReadRepository)
    {
        // Проверка, что название не занято, либо занято запросом, который сейчас и редактируют
        RuleFor(x => x.Name)
            .MustAsync(async (model, name, ct) =>
            {
                var found = await groupReadRepository.GetByNameAsync(name, ct);
                return found is null || found.Id == model.Id;
            })
            .WithMessage("Название группы уже занято");
    }
}
