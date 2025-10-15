using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Web.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с администратором
/// </summary>
public class AdminController : Controller
{
    private readonly IAuthorizeService authorizeService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AdminController"/>
    /// </summary>
    public AdminController(IAuthorizeService authorizeService)
    {
        this.authorizeService = authorizeService;
    }
    /// <summary>
    /// Отображение формы авторизации
    /// </summary>
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl,
        CancellationToken cancellationToken)
    {
        if (!await authorizeService.CheckCredentials(username, password, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
            return View();
        }

        var claim = new List<Claim>
        {
            new(ClaimTypes.Name, username)
        };
        var claimsIdentity = new ClaimsIdentity(claim, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Home","Admin");
    }


    /// <summary>
    /// Отображение главной формы
    /// </summary>
    [Authorize]
    [HttpGet]
    public IActionResult Home()
    {
        return View();
    }

    /// <summary>
    /// Выйти из системы
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    /// <summary>
    /// Отображение страницы с информацией об ошибке
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
