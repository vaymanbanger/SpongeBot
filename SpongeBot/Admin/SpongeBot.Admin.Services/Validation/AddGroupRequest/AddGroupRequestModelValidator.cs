using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.AddGroupRequest;

/// <summary>
/// Валидатор для <see cref="AddGroupRequestModel"/>, когда она используется для редактирования
/// </summary>
public class AddGroupRequestModelValidator : AddGroupRequestBaseModelValidator<AddGroupRequestModel>,
    IAdminValidator
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="AddGroupRequestModelValidator"/>
    /// </summary>
    public AddGroupRequestModelValidator(IAddGroupRequestReadRepository addGroupRequestReadRepository)
    {
        // Проверка, что название не занято, либо занято запросом, который сейчас и редактируют
        RuleFor(x => x.Name)
            .MustAsync(async (model, name, ct) =>
            {
                var found = await addGroupRequestReadRepository.GetByName(name, ct);
                return found is null || found.Id == model.Id;
            })
            .WithMessage("Название группы уже занято");
    }
}
