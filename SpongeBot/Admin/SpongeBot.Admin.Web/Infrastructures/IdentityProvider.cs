using System.Security.Claims;
using NgSoftware.SpongeBot.Admin.Web.Infrastructures.Constants;
using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures;

/// <summary>
/// Поставщик опознания личности
/// </summary>
public class IdentityProvider : IIdentityProvider
{

    private readonly IEnumerable<Claim> claims;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="IdentityProvider"/>
    /// </summary>
    public IdentityProvider(IHttpContextAccessor httpContextAccessor)
    {
        claims = httpContextAccessor.HttpContext?.User.Claims ?? [];
    }

    /// <inheritdoc cref="IIdentityProvider.Name"/>
    public string Name => claims.FirstOrDefault(x => x.Type == WebConstants.Identity.Name)?.Value ?? "Anonymous";

    /// <inheritdoc cref="IIdentityProvider.Id"/>
    public int Id => int.TryParse(claims.FirstOrDefault(x => x.Type == WebConstants.Identity.Id)?.Value, out var value)
        ? value
        : 0;

    /// <inheritdoc cref="IIdentityProvider.Claims"/>
    public IEnumerable<KeyValuePair<string, string>> Claims
        => claims.Select(x => new KeyValuePair<string, string>(x.Type, x.Value));
}
