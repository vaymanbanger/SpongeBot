using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

/// <summary>
/// Модель создания группы
/// </summary>
public class GroupCreateModel : GroupBaseModel
{
    /// <summary>
    /// Идентификаторы <see cref="Learner"/>
    /// </summary>
    [Required]
    public ICollection<LearnerCreateModel> Learners { get; set; } =  new List<LearnerCreateModel>();
}
