using AutoMapper;
using NgSoftware.SpongeBot.Admin.Repositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Admin.Web.AutoMapper;
using NgSoftware.SpongeBot.Admin.Web.Components.Tabs;
using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Providers;
using NgSoftware.SpongeBot.Admin.Web.Infrastructures;
using NgSoftware.SpongeBot.Common.Core.Implementations;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;
using Module = NgSoftware.SpongeBot.Common.Mvc.Module;
using SpongeBotConfiguration = NgSoftware.SpongeBot.Admin.Web.Infrastructures.Configuration.SpongeBotConfiguration;

namespace NgSoftware.SpongeBot.Admin.Web.DI;

/// <inheritdoc />
public class ApiModule : Module
{
    /// <inheritdoc />
    protected override void Load(IServiceCollection services)
    {
        services.RegisterAsImplementedInterfaces<DateTimeProvider>(ServiceLifetime.Singleton);
        services.RegisterAsImplementedInterfaces<SpongeBotConfiguration>(ServiceLifetime.Singleton);
        services.RegisterAsImplementedInterfaces<IdentityProvider>(ServiceLifetime.Scoped);
        services.RegisterAsImplementedInterfaces<DbWriterContext>(ServiceLifetime.Scoped);
        services.RegisterAssemblyInterfacesAssignableTo<IAdminRepositoriesAnchor>(ServiceLifetime.Scoped);
        services.AddSingleton<IMapper>(_ =>
        {
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ServiceProfile>();
                cfg.AddProfile<MvcProfile>();
            });
            var mapper = mapperConfig.CreateMapper();
            return mapper;
        });
        services.AddHttpContextAccessor();

        // TODO Проблема с регистрацией завиимостей IRouteBasedTabProvider
        var validatorsAssembly = typeof(AdminValidateService).Assembly;
        services.RegisterImplementationsOf<IAdminValidator>(validatorsAssembly, ServiceLifetime.Scoped);
        var tabProvidersAssembly = typeof(GroupManagementProvider).Assembly;
        services.RegisterImplementationsOf<IRouteBasedTabProvider>(tabProvidersAssembly, ServiceLifetime.Singleton);
        services.AddSingleton<TabGroupContext>();
    }
}
