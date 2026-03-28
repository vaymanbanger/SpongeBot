using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Assignment;

/// <summary>
/// Валидатор для <see cref="AssignmentCreateModel"/>
/// </summary>
public class AssignmentCreateModelValidator : AssignmentBaseModelValidator<AssignmentCreateModel>,
    IAdminValidator
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="AssignmentCreateModelValidator"/>
    /// </summary>
    public AssignmentCreateModelValidator()
    {

    }
}
