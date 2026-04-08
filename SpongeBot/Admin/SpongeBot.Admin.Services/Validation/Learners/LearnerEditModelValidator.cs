using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.Learners;

/// <summary>
/// Валидация <see cref="LearnerEditModel"/>
/// </summary>
public sealed class LearnerEditModelValidator : BaseLearnerModelValidator<LearnerEditModel>, IAdminValidator
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerEditModelValidator"/>
    /// </summary>
    public LearnerEditModelValidator()
    { }
}
