using FluentAssertions;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на сервис авторизации
/// </summary>
public class AuthorizeServiceTests
{
    private AuthConfig config = new() { Login = "admin", Password = "admin" };
    private IAuthorizeService authorizeService;

    /// <summary>
    /// ctor
    /// </summary>
    public AuthorizeServiceTests()
    {
        authorizeService = new AuthorizeService(config);
    }

    /// <summary>
    /// Проверка пользователя должна вернуть true
    /// </summary>
    [Fact]
    public async Task CheckCredentialsShouldReturnTrue()
    {
        // Act
        var result = await authorizeService.CheckCredentials(config.Login, config.Password, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
    }

    /// <summary>
    /// Проверка пользователя должна вернуть false для неверного логина
    /// </summary>
    [Fact]
    public async Task CheckCredentialsShouldReturnFalseForLogin()
    {
        // Act
        var result = await authorizeService.CheckCredentials(Guid.NewGuid().ToString(), config.Password, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    /// <summary>
    /// Проверка пользователя должна вернуть false для неверного пароля
    /// </summary>
    [Fact]
    public async Task CheckCredentialsShouldReturnFalseForPassword()
    {
        // Act
        var result = await authorizeService.CheckCredentials(config.Password, Guid.NewGuid().ToString(), CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }
}
