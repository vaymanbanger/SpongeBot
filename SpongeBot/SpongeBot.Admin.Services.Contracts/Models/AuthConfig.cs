namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

/// <summary>
/// Конфигурация сервиса авторизации
/// </summary>
public class AuthConfig
{
    /// <summary>
    /// Правильный логин
    /// </summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>
    /// Правильный пароль
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
