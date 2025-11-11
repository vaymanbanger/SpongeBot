using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures;

/// <inheritdoc />
public class DbWriterContext : IDbWriterContext
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="DbWriterContext"/>
    /// </summary>
    public DbWriterContext(IWriter writer,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        IIdentityProvider identityProvider)
    {
        Writer = writer;
        UnitOfWork = unitOfWork;
        DateTimeProvider = dateTimeProvider;
        IdentityProvider = identityProvider;
    }

    /// <inheritdoc />
    public IWriter Writer { get; }

    /// <inheritdoc />
    public IUnitOfWork UnitOfWork { get; }

    /// <inheritdoc />
    public IDateTimeProvider DateTimeProvider { get; }

    /// <inheritdoc />
    public IIdentityProvider IdentityProvider { get; }
}
