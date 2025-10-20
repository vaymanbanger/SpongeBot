using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <inheritdoc cref="IAuthorizeService" />
public class AuthorizeService(AuthConfig config) : IAuthorizeService, IAdminServicesAnchor
{
    Task<bool> IAuthorizeService.CheckCredentials(string login, string password, CancellationToken cancellationToken)
        => Task.FromResult(login == config.Login && password == config.Password);
}
