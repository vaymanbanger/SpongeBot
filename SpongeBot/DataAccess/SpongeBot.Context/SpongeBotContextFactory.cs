using Microsoft.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Context;

/// <summary>
/// Фабрика для контекста <see cref="SpongeBotContext"/>
/// </summary>
public class SpongeBotContextFactory
{
    /// <summary>
    /// Выполняет миграцию базы данных <see cref="SpongeBotContext"/>
    /// </summary>
    public static async Task Migrate(string[] args)
    {
        await using var context = new SpongeBotDesignTimeContextFactory().CreateDbContext(args);
        await context.Database.MigrateAsync();
    }
}
