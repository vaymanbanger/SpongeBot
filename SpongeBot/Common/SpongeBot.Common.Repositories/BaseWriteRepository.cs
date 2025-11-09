using System.Diagnostics.CodeAnalysis;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Repositories.Contracts;
using NgSoftware.SpongeBot.Context.Contracts;
using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Common.Repositories;

/// <summary>
/// Базовый класс репозитория записи данных
/// </summary>
public abstract class BaseWriteRepository<T> : IDbWriter<T> where T : class, IEntity
{
    /// <inheritdoc cref="IDbWriterContext"/>
    private readonly IDbWriterContext writerContext;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="BaseWriteRepository{T}"/>
    /// </summary>
    protected BaseWriteRepository(IDbWriterContext writerContext)
    {
        this.writerContext = writerContext;
    }

    /// <inheritdoc cref="IDbWriter{T}"/>
    public virtual void Add([NotNull] T entity)
        => writerContext.Writer.Add(entity);

    /// <inheritdoc cref="IDbWriter{T}"/>
    public void Update([NotNull] T entity)
        => writerContext.Writer.Update(entity);

    /// <inheritdoc cref="IDbWriter{T}"/>
    public void Delete([NotNull] T entity)
    {
        if (entity is IEntitySoftDeleted softDeletedEntity)
        {
            softDeletedEntity.DeletedAt = writerContext.DateTimeProvider.UtcNow;
            writerContext.Writer.Update(entity);
        }
        else
        {
            writerContext.Writer.Delete(entity);
        }
    }
}
