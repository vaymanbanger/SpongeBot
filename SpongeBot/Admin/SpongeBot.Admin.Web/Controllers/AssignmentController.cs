using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с задачами
/// </summary>
[Authorize]
[Route("tasks")]
public class AssignmentController : Controller
{
    /// <summary>
    /// Отображение активных заданий
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        // TODO: После пуша задачи #34 - сделать вывод активных заданий

        return View();
    }
}
