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
        var model = new LoginViewModel { ReturnUrl = returnUrl };
        return View(model);
    }

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel loginViewModel, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(loginViewModel);
        }

        if (!await authorizeService.CheckCredentials(loginViewModel.Username, loginViewModel.Password, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
            return View(loginViewModel);
        }

        var claim = new List<Claim>
        {
            new(ClaimTypes.Name, loginViewModel.Username)
        };
        var claimsIdentity = new ClaimsIdentity(claim, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        if (!string.IsNullOrEmpty(loginViewModel.ReturnUrl) && Url.IsLocalUrl(loginViewModel.ReturnUrl))
        {
            return Redirect(loginViewModel.ReturnUrl);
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
