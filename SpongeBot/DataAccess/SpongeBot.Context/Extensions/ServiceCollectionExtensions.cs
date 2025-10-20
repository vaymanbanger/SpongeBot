using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace NgSoftware.SpongeBot.Context.Extensions;

/// <summary>
/// Методы расширения для <see cref="IServiceCollection"/>
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет контекст данных
    /// </summary>
    public static void AddSpongeBotContext(this IServiceCollection serviceCollection, bool isDevelopment)
    {
        serviceCollection.TryAddSingleton<DbContextOptions<SpongeBotContext>>(provider =>
        {
            var configuration = provider.GetRequiredService<ISpongeBotContextConfiguration>();
            var dbContextOptions = new DbContextOptions<SpongeBotContext>(new Dictionary<Type, IDbContextOptionsExtension>());
            var optionsBuilder = new DbContextOptionsBuilder<SpongeBotContext>(dbContextOptions)
                .UseApplicationServiceProvider(provider)
                .UseNpgsql(configuration.ConnectionString);
            if (isDevelopment)
            {
                optionsBuilder = optionsBuilder.LogTo(Console.WriteLine);
            }

            return optionsBuilder.Options;
        });

        serviceCollection.TryAddSingleton<DbContextOptions>(provider
            => provider.GetRequiredService<DbContextOptions<SpongeBotContext>>());

        serviceCollection.TryAddScoped<SpongeBotContext>();
        var interfaces = typeof(SpongeBotContext).GetTypeInfo()
            .ImplementedInterfaces
            .Where(i => i != typeof(IDisposable) && (i.IsPublic));

        foreach (Type interfaceType in interfaces)
        {
            serviceCollection.TryAdd(new ServiceDescriptor(interfaceType,
                provider => provider.GetRequiredService<SpongeBotContext>(),
                ServiceLifetime.Scoped));
        }
    }
}
