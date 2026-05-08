using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IAssignmentResultReadRepository"/>
public class AssignmentResultReadRepository(IReader reader) : IAssignmentResultReadRepository, IAdminRepositoriesAnchor
{
    async Task<AssignmentResult?> IAssignmentResultReadRepository.GetByGroupAssignmentIdAndLearnerIdAsync(
        int groupAssignmentId,
        int learnerId,
        CancellationToken cancellationToken)
    {
        return await reader.Read<AssignmentResult>()
            .FirstOrDefaultAsync(x => x.GroupAssignmentId == groupAssignmentId && x.LearnerId == learnerId,
                cancellationToken);
    }
}
