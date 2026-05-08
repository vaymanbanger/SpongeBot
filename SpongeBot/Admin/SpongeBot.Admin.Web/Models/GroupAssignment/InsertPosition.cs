using System.ComponentModel.DataAnnotations;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Направление вставки задания относительно выбранного
/// </summary>
public enum InsertPosition
{
    /// <summary>
    /// Вставить после выбранного задания
    /// </summary>
    [Display(Name = "После")]
    After = 0,

    /// <summary>
    /// Вставить перед выбранным заданием
    /// </summary>
    [Display(Name = "До")]
    Before = 1
}
