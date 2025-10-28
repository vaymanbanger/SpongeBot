using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Extensions;

/// <summary>
/// Расширения для IQueryable
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// Подгружает модель групп с количеством учеников
    /// </summary>
    public static IQueryable<GroupWithLearnersCount> SelectModelWithLearnersCount(this IQueryable<Group> query)
        => query.Select(g => new GroupWithLearnersCount
        {
            Id = g.Id,
            Name = g.Name,
            Description = g.Description,
            TelegramChatId = g.TelegramChatId,
            LearnerCount = g.Learners.Count
        });
}
