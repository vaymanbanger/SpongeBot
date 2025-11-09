using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.Extensions;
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
            .SelectModelWithLearnersCount()
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<IReadOnlyCollection<GroupWithLearnersCount>> IGroupReadRepository.GetAllArchiveAsync(CancellationToken cancellationToken)
        => reader.Read<Group>()
            .DeletedAt()
            .SelectModelWithLearnersCount()
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<GroupWithLearners?> IGroupReadRepository.GetByIdAsync(int id, CancellationToken cancellationToken)
        => reader.Read<Group>()
            .NotDeletedAt()
            .ById(id)
            .SelectModelWithLearners()
            .FirstOrDefaultAsync(cancellationToken);

    Task<IReadOnlyCollection<GroupWithLearners>> IGroupReadRepository.GetByGroupNameOrSurnameAsync(string name, CancellationToken cancellationToken)
        => reader.Read<Group>()
            .NotDeletedAt()
            .GetByGroupNameOrSurname(name)
            .SelectModelWithLearners()
            .ToReadOnlyCollectionAsync(cancellationToken);
}
