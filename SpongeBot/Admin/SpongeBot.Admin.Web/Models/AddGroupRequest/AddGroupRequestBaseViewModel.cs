using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Базовые поля моделей представления запроса на добавление группы
/// </summary>
public class AddGroupRequestBaseViewModel
{
    /// <summary>
    /// Название (номер) группы
    /// </summary>
    [Required(ErrorMessage = "Название не должно быть пустым")]
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание для группы
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
