using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с контроллером
/// </summary>
[Authorize]
public class GroupsController : Controller
{
    /// <summary>
    /// Отображение формы групп
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}

