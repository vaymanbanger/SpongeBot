using NgSoftware.SpongeBot.Admin.Services;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures;

/// <summary>
/// Методы расширения для регистрации зависимостей
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Добавить сервисы админки
    /// </summary>
    public static void ConfigureAdminServices(this IServiceCollection services, IConfiguration configuration)
    {
        var authConfig = configuration.GetSection("AuthConfig").Get<AuthConfig>()!;
        services.AddSingleton<AuthConfig>(_ => authConfig);

        services.RegisterAssemblyInterfacesAssignableTo<IAdminServicesAnchor>(ServiceLifetime.Scoped);
    }
}
