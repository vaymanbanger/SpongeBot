using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Web.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Заглушка
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Заглушка
    /// </summary>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Заглушка
    /// </summary>
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Заглушка
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
