using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Common.Core.Contracts.Pagination;
using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Common.Repositories;

/// <summary>
/// Общие спецификации чтения
/// </summary>
public static class CommonSpecs
{
    /// <summary>
    /// Фильтр по статусу удаления
    /// Если true — включает удалённые записи; false - включает только активные
    /// </summary>
    public static IQueryable<TEntity> OnlyDeleted<TEntity>(this IQueryable<TEntity> query, bool onlyDeleted = true)
        where TEntity : class, IEntitySoftDeleted
        => query.Where(x => onlyDeleted
            ? x.DeletedAt != null // только удаленные
            : x.DeletedAt == null); // только активные

    /// <summary>
    /// Активные. Не удаленные.
    /// </summary>
    public static IQueryable<TEntity> NotDeletedAt<TEntity>(this IQueryable<TEntity> query, bool apply = true)
        where TEntity : class, IEntitySoftDeleted
        => query.Where(x => !apply || x.DeletedAt == null);

    /// <summary>
    /// Архивные. Удаленные.
    /// </summary>
    public static IQueryable<TEntity> DeletedAt<TEntity>(this IQueryable<TEntity> query)
        where TEntity : class, IEntitySoftDeleted
        => query.Where(x => x.DeletedAt != null);

    /// <summary>
    /// По идентификатору
    /// </summary>
    public static IQueryable<TEntity> ById<TEntity>(this IQueryable<TEntity> query, int id)
        where TEntity : class, IEntityWithId
        => query.Where(x => x.Id == id);

    /// <summary>
    /// По идентификаторам
    /// </summary>
    public static IQueryable<TEntity> ByIds<TEntity>(this IQueryable<TEntity> query, IReadOnlyCollection<int> ids)
        where TEntity : class, IEntityWithId
    {
        var qty = ids.Count;
        return qty switch
        {
            0 => query.Where(x => false),
            1 => query.ById(ids.First()),
            _ => query.Where(x => ids.Contains(x.Id))
        };
    }

    /// <summary>
    /// Возвращает <see cref="IReadOnlyCollection{TEntity}"/>
    /// </summary>
    public static Task<IReadOnlyCollection<TEntity>> ToReadOnlyCollectionAsync<TEntity>(this IQueryable<TEntity> query,
        CancellationToken cancellationToken)
        => query.ToListAsync(cancellationToken)
            .ContinueWith(x => new ReadOnlyCollection<TEntity>(x.Result) as IReadOnlyCollection<TEntity>,
                cancellationToken);

    /// <summary>
    /// Применить пагинацию к запросу
    /// </summary>
    public static IQueryable<TEntity> WithPagination<TEntity, TFilter>(this IQueryable<TEntity> query,
        PagedCollectionRequest<TFilter> pagedRequest)
        => query.Skip(pagedRequest.Offset).Take(pagedRequest.PageSize);

    /// <summary>
    /// Преобразовать пагинированный запрос в страницу
    /// </summary>
    /// <param name="query">Запрос к БД с уже применённой фильтрацией и прочим</param>
    /// <param name="pagedRequest">Данные о пагинации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <typeparam name="T">Выходной тип модели</typeparam>
    /// <typeparam name="TPage">Конкретный тип страницы</typeparam>
    /// <typeparam name="TFilter">Тип фильтра</typeparam>
    /// <returns>Возвращает страницу с применённой пагинацией</returns>
    public static async Task<TPage> ToPage<T, TPage, TFilter>(this IQueryable<T> query,
        PagedCollectionRequest<TFilter> pagedRequest,
        CancellationToken cancellationToken)
        where TPage : CollectionPage<T>, new()
    {
        var count = await query.CountAsync(cancellationToken);
        var items = await query.WithPagination(pagedRequest).ToListAsync(cancellationToken);

        return new()
        {
            Items = items,
            TotalCount = count
        };
    }

    /// <summary>
    /// Преобразовать пагинированный запрос в страницу с последующей выборкой на стороне приложения
    /// </summary>
    /// <param name="query">Запрос к БД с уже применённой фильтрацией и прочим</param>
    /// <param name="pagedRequest">Данные о пагинации</param>
    /// <param name="afterQuerySelection">Функция для выборки через Select</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <typeparam name="T">Выходной тип модели</typeparam>
    /// <typeparam name="TPage">Конкретный тип страницы</typeparam>
    /// <typeparam name="TFilter">Тип фильтра</typeparam>
    /// <typeparam name="TRequest">Исходный тип</typeparam>
    /// <returns>Возвращает страницу с применённой пагинацией</returns>
    public static async Task<TPage> ToPage<T, TRequest, TPage, TFilter>(this IQueryable<TRequest> query,
        PagedCollectionRequest<TFilter> pagedRequest,
        Func<TRequest, T> afterQuerySelection,
        CancellationToken cancellationToken)
        where TPage : CollectionPage<T>, new()
    {
        var count = await query.CountAsync(cancellationToken);
        var items = await query.WithPagination(pagedRequest).ToListAsync(cancellationToken);

        return new()
        {
            Items = items.Select(afterQuerySelection).ToList(),
            TotalCount = count
        };
    }
}
