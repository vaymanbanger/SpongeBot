using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер домашней страницы
/// </summary>
[Authorize]
public class HomeController : Controller
{
    /// <summary>
    /// Отображение главной формы
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
