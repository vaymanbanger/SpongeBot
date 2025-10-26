using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Web.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с контроллером
/// </summary>
[Authorize]
public class GroupController : Controller
{
    /// <summary>
    /// Отображение формы групп
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        var group = new List<GroupViewModel>
        {
            new()
            {
                Id = 1,
                Name = "ИП-22-3",
                Description = "Инструментальные средства разработки программного обеспечения",
                LearnersCount = 25
            },
            new()
            {
                Id = 2,
                Name = "ИП-21-3",
                Description = "Инструментальные средства разработки программного обеспечения",
                LearnersCount = 20
            },
            new()
            {
                Id = 3,
                Name = "ИП-20-3",
                Description = "Системное программирование",
                LearnersCount = 23
            },
            new()
            {
                Id = 4,
                Name = "ИП-24-7К",
                Description = "Инструментальные средства разработки программного обеспечения",
                LearnersCount = 30
            }
        };
        return View(group);
    }
}

