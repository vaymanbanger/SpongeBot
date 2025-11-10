using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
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

    Task<IReadOnlyCollection<GroupWithLearnersCount>> IGroupReadRepository.GetAllActiveAsync(CancellationToken cancellationToken)
        => reader.Read<Group>()
            .NotDeletedAt()
            .Select(g => new GroupWithLearnersCount
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    TelegramChatId = g.TelegramChatId,
                    LearnerCount = g.Learners.Count
                })
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<IReadOnlyCollection<GroupWithLearnersCount>> IGroupReadRepository.GetAllArchiveAsync(CancellationToken cancellationToken)
        => reader.Read<Group>()
            .DeletedAt()
            .Select(g => new GroupWithLearnersCount
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                TelegramChatId = g.TelegramChatId,
                LearnerCount = g.Learners.Count
            })
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<GroupWithLearners?> IGroupReadRepository.GetByIdAsync(int id, CancellationToken cancellationToken)
        => reader.Read<Group>()
            .NotDeletedAt()
            .ById(id)
            .Select(g => new GroupWithLearners()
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
            })
            .FirstOrDefaultAsync(cancellationToken);

    Task<IReadOnlyCollection<GroupWithLearners>> IGroupReadRepository.GetByGroupNameOrSurnameAsync(string name, CancellationToken cancellationToken)
        => reader.Read<Group>()
            .NotDeletedAt()
            .Where(g => g.Name == name || g.Learners.Any(l => l.LastName == name))
            .Select(g => new GroupWithLearners()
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
            })
            .ToReadOnlyCollectionAsync(cancellationToken);
}
