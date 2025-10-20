using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Context.Contracts;

/// <summary>
/// Определяет контекст репозитория записи сущностей
/// </summary>
public interface IDbWriterContext
{
    /// <inheritdoc cref="IWriter"/>
    IWriter Writer { get; }

    /// <inheritdoc cref="IUnitOfWork"/>
    IUnitOfWork UnitOfWork { get; }

    /// <inheritdoc cref="IDateTimeProvider"/>
    IDateTimeProvider DateTimeProvider { get; }

    /// <inheritdoc cref="IIdentityProvider"/>
    IIdentityProvider IdentityProvider { get; }
}
