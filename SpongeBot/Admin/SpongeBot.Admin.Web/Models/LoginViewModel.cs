namespace NgSoftware.SpongeBot.Admin.Web.Models;

/// <summary>
/// Модель авторизации
/// </summary>
public class LoginViewModel
{
    /// <summary>
    /// Логин пользователя
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// URL, куда надо перенаправить пользователя
    /// </summary>
    public string? ReturnUrl { get; set; }
}
