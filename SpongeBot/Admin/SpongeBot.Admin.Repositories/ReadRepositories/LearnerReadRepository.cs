using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="ILearnerReadRepository"/>
public class LearnerReadRepository : ILearnerReadRepository, IAdminRepositoriesAnchor
{
    private readonly IReader reader;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerReadRepository"/>
    /// </summary>
    public LearnerReadRepository(IReader reader)
    {
        this.reader = reader;
    }

    Task<IReadOnlyCollection<Learner>> ILearnerReadRepository.GetAllByGroupIdAsync(int groupId, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .Where(x => x.GroupId == groupId)
            .OrderBy(x => x.LastName)
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<Learner?> ILearnerReadRepository.GetByIdAsync(int id, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    Task<IReadOnlyCollection<LearnerWithResultsData>> ILearnerReadRepository.GetLearnersWithResultsAsync(int groupId, CancellationToken cancellationToken)
        => reader.Read<Learner>()
            .Where(x => x.GroupId == groupId)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Patronymic)
            .Select(ToLearnerWithResultsProjection)
            .ToReadOnlyCollectionAsync(cancellationToken);

    private static Expression<Func<Learner, LearnerWithResultsData>> ToLearnerWithResultsProjection
        => l => new LearnerWithResultsData
        {
            Id = l.Id,
            FirstName = l.FirstName,
            LastName = l.LastName,
            Patronymic = l.Patronymic,
            Results = l.AssignmentResults.Select(r => new LearnerAssignmentResultData
            {
                GroupAssignmentId = r.GroupAssignmentId,
                Rate = r.Rate,
                VerificationState = r.VerificationState,
                VerificationStartTime = r.VerificationStartTime,
                VerificationEndTime = r.VerificationEndTime,
            }).ToList(),
        };
}
