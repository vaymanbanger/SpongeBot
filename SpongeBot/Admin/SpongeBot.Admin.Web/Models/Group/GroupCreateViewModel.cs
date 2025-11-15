using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель для создания/редактирования группы
/// </summary>
public class GroupCreateViewModel : GroupBaseViewModel
{
    /// <summary>
    /// Идентификаторы <see cref="Learner"/>
    /// </summary>
    [Required(AllowEmptyStrings = true)]
    public ICollection<LearnerCreateViewModel> Learners { get; set; } =  new List<LearnerCreateViewModel>();
}
