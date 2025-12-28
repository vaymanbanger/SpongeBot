using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.AddGroupRequest;

/// <summary>
/// Валидатор для <see cref="CreateAddGroupRequestModel"/>
/// </summary>
public class CreateAddGroupRequestModelValidator : AddGroupRequestBaseModelValidator<CreateAddGroupRequestModel>,
    IAdminValidator
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="CreateAddGroupRequestModelValidator"/>
    /// </summary>
    public CreateAddGroupRequestModelValidator(IAddGroupRequestReadRepository addGroupRequestReadRepository)
    {
        // Проверка, что название не занято
        RuleFor(x => x.Name)
            .MustAsync(async (x, ct) =>
            {
                var found = await addGroupRequestReadRepository.GetByName(x, ct);
                return found is null;
            })
            .WithMessage("Название группы уже занято");

    }
}
