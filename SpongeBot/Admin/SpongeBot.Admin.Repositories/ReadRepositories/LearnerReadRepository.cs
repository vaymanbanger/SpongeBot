using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="ILearnerReadRepository" />
public class LearnerReadRepository(IReader reader) : ILearnerReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<Learner>> ILearnerReadRepository.GetAll(int id, LearnerFilter filter, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .Where(x => filter.WithDeleted || x.DeletedAt == null)
            .Where(x => x.GroupId == id)
            .OrderBy(x => x.LastName)
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<Learner?> ILearnerReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
