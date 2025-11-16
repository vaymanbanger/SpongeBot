using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Learners;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="ILearnerReadRepository" />
public class LearnerReadRepository(IReader reader) : ILearnerReadRepository, IAdminRepositoriesAnchor
{
    async Task<LearnersPage> ILearnerReadRepository.GetAll(LearnersPagedRequest request, CancellationToken cancellationToken)
    {
        var query = reader.Read<Learner>()
            .Where(x => request.Filter.WithDeleted || x.DeletedAt == null)
            .Where(x => x.GroupId == request.GroupId)
            .OrderBy(x => x.LastName);
        return new()
        {
            Items = await query.WithPagination(request).ToReadOnlyCollectionAsync(cancellationToken),
            TotalCount = await query.CountAsync(cancellationToken),
        }; //todo использовать метод ToPage
    }

    Task<Learner?> ILearnerReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
