using NgSoftware.SpongeBot.Admin.Repositories;
using NgSoftware.SpongeBot.Common.Core.Implementations;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;
using Module = NgSoftware.SpongeBot.Common.Mvc.Module;
using SpongeBotConfiguration = NgSoftware.SpongeBot.Admin.Web.Infrastructures.SpongeBotConfiguration;

namespace NgSoftware.SpongeBot.Admin.Web.DI;

/// <inheritdoc />
public class ApiModule : Module
{
    /// <inheritdoc />
    protected override void Load(IServiceCollection services)
    {
        services.RegisterAsImplementedInterfaces<DateTimeProvider>(ServiceLifetime.Singleton);
        services.RegisterAsImplementedInterfaces<SpongeBotConfiguration>(ServiceLifetime.Singleton);
        services.RegisterAssemblyInterfacesAssignableTo<IAdminRepositoriesAnchor>(ServiceLifetime.Scoped);
        services.AddHttpContextAccessor();
    }
}
