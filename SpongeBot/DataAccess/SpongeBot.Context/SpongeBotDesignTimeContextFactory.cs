using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NgSoftware.SpongeBot.Context;

/// <summary>
/// Фабрика для создания контекста в DesignTime
/// </summary>
public class SpongeBotDesignTimeContextFactory : IDesignTimeDbContextFactory<SpongeBotContext>
{
    /// <summary>
    /// Название параметра строки подключения для мигрирования базы данных
    /// </summary>
    public const string MigrateDatabaseKey = "--migrate-context";

    /// <summary>
    /// Creates a new instance of a derived context
    /// </summary>
    /// <remarks>
    /// 1) dotnet tool install --global dotnet-ef
    /// 2) dotnet tool update --global dotnet-ef
    /// 3) dotnet ef migrations add [name] --project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --startup-project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --context NgSoftware.SpongeBot.Context.SpongeBotContext
    /// 4) dotnet ef database update --project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --startup-project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --context NgSoftware.SpongeBot.Context.SpongeBotContext
    /// 5) dotnet ef database update [targetMigrationName] --project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --startup-project DataAccess\SpongeBot.Context\SpongeBot.Context.csproj --context NgSoftware.SpongeBot.Context.SpongeBotContext
    /// </remarks>
    public SpongeBotContext CreateDbContext(string[] args)
    {
        var connectionString = "Host=localhost;Port=5432;Database=spongebot;Username=postgres;Password=Qwerty123456!";
        if (args.Length > 1)
        {
            var index = Array.FindIndex(args, row => row.Contains(MigrateDatabaseKey, StringComparison.InvariantCulture));
            if (index != -1 && index + 1 < args.Length)
            {
                connectionString = args[index + 1];
            }
        }
        var options = new DbContextOptionsBuilder<SpongeBotContext>()
            .UseNpgsql(connectionString)
            .LogTo(Console.WriteLine)
            .Options;

        return new SpongeBotContext(options);
    }
}
