using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IGroupReadRepository"/>
public class GroupReadRepository : IGroupReadRepository, IAdminRepositoriesAnchor
{
    private readonly IReader reader;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupReadRepository"/>
    /// </summary>
    public GroupReadRepository(IReader reader)
    {
        this.reader = reader;
    }

    Task<IReadOnlyCollection<GroupWithLearnersCount>> IGroupReadRepository.GetAllAsync(CancellationToken cancellationToken)
        => reader.Read<Group>().Select(g => new GroupWithLearnersCount
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                TelegramChatId = g.TelegramChatId,
                LearnerCount = g.Learners.Count
            })
            .ToReadOnlyCollectionAsync(cancellationToken);
}
