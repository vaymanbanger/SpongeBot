namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис авторизации
/// </summary>
public interface IAuthorizeService
{
    /// <summary>
    /// Проверяет, что существует пользователь с указанным логином и паролем
    /// </summary>
    Task<bool> CheckCredentials(string login, string password, CancellationToken cancellationToken);
}
