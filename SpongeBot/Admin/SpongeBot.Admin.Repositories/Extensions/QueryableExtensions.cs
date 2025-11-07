using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

namespace NgSoftware.SpongeBot.Admin.Repositories.Extensions;

/// <summary>
/// Расширения для IQueryable
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// Подгружает модель групп с учениками
    /// </summary>
    public static IQueryable<GroupWithLearners> SelectModelWithLearners(this IQueryable<Group> query)
        => query.Select(g => new GroupWithLearners()
        {
            Id = g.Id,
            Name = g.Name,
            Description = g.Description,
            TelegramChatId = g.TelegramChatId,
            Learners = g.Learners.Select(l => new Learner
            {
                Id = l.Id,
                FirstName = l.FirstName,
                LastName = l.LastName,
                GroupId = l.GroupId,
            })
        });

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

    /// <summary>
    /// Поиск по имени группы, или по фамилии
    /// </summary>
    public static IQueryable<GroupWithLearners>  GetByGroupNameOrSurname(this IQueryable<GroupWithLearners> query, string name)
        => query.Where(g => g.Name == name || g.Learners.Any(l => l.LastName == name));
}
