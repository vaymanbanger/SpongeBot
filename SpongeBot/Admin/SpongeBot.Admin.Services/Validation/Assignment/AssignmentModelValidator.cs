using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Assignment;

/// <summary>
/// Валидатор для <see cref="AssignmentModel"/>, когда она используется для редактирования
/// </summary>
public class AssignmentModelValidator : AssignmentBaseModelValidator<AssignmentModel>,
        IAdminValidator
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="AssignmentModelValidator"/>
    /// </summary>
    public AssignmentModelValidator()
    {
    }
}
