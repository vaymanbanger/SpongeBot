using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts;

/// <summary>
/// Общие спецификации чтения
/// </summary>
public static class CommonSpecs
{
    /// <summary>
    /// Активные. Не удаленные.
    /// </summary>
    public static IQueryable<TEntity> NotDeletedAt<TEntity>(this IQueryable<TEntity> query)
        where TEntity : class, IEntitySoftDeleted
        => query.Where(x => x.DeletedAt == null);

    /// <summary>
    /// Архивные. Удаленные.
    /// </summary>
    public static IQueryable<TEntity> DeletedAt<TEntity>(this IQueryable<TEntity> query)
        where TEntity : class, IEntitySoftDeleted
        => query.Where(x => x.DeletedAt != null);

    /// <summary>
    /// Возвращает <see cref="IReadOnlyCollection{TEntity}"/>
    /// </summary>
    public static Task<IReadOnlyCollection<TEntity>> ToReadOnlyCollectionAsync<TEntity>(this IQueryable<TEntity> query,
        CancellationToken cancellationToken)
        => query.ToListAsync(cancellationToken)
            .ContinueWith(x => new ReadOnlyCollection<TEntity>(x.Result) as IReadOnlyCollection<TEntity>,
                cancellationToken);
}
