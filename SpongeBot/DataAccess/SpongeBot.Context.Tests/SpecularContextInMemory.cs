using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Context.Tests;

/// <summary>
/// Класс <see cref="SpongeBotContext"/> для тестов с базой в памяти. Один контекст на тест
/// </summary>
public class SpongeBotContextInMemory : IAsyncDisposable
{
    /// <summary>
    /// Контекст <see cref="SpongeBotContext"/>
    /// </summary>
    protected SpongeBotContext Context { get; }

    /// <inheritdoc cref="IDbWriterContext"/>
    protected IDbWriterContext WriterContext => new TestWriterContext(Context, Context);

    /// <inheritdoc cref="IUnitOfWork"/>
    protected IUnitOfWork UnitOfWork => Context;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotContextInMemory"/>
    /// </summary>
    protected SpongeBotContextInMemory()
    {
        var optionsBuilder = new DbContextOptionsBuilder<SpongeBotContext>()
            .UseInMemoryDatabase($"SpongeBotTests{Guid.NewGuid()}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
        Context = new SpongeBotContext(optionsBuilder.Options);
    }

    /// <inheritdoc cref="IAsyncDisposable"/>
    public async ValueTask DisposeAsync()
    {
        await Context.Database.EnsureDeletedAsync();
        await Context.DisposeAsync();
    }
}
