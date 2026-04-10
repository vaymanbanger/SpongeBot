using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Learners;

/// <summary>
/// Валидация <see cref="LearnerCreateModel"/>
/// </summary>
public sealed class LearnerCreateModelValidator : BaseLearnerModelValidator<LearnerCreateModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerCreateModelValidator"/>
    /// </summary>
    public LearnerCreateModelValidator()
    { }
}
