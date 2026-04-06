using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using NgSoftware.SpongeBot.Admin.Repositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Admin.Verifiers;
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
using NgSoftware.SpongeBot.Admin.Web.AutoMapper;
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
            }, NullLoggerFactory.Instance);
            var mapper = mapperConfig.CreateMapper();
            return mapper;
        });
        services.AddHttpContextAccessor();

        var validatorsAssembly = typeof(AdminValidateService).Assembly;
        services.RegisterImplementationsOf<IAdminValidator>(validatorsAssembly, ServiceLifetime.Scoped);
        services.RegisterMultipleInterfacesAssignableTo<IVerifier, IVerifiersAnchor>(ServiceLifetime.Singleton);
    }
}
