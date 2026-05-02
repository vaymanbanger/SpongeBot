using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IGroupAssignmentReadRepository"/>
public class GroupAssignmentReadRepository(IReader reader) : IGroupAssignmentReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<GroupAssignmentData>> IGroupAssignmentReadRepository.GetByGroupIdAsync(int groupId, CancellationToken cancellationToken)
        => reader.Read<GroupAssignment>()
            .NotDeletedAt()
            .Where(x => x.GroupId == groupId)
            .OrderBy(x => x.Order)
            .Select(ToGroupAssignmentDataProjection)
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<IReadOnlyCollection<Assignment>> IGroupAssignmentReadRepository.GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken)
    {
        // Получаем IDs заданий, уже добавленных в группу
        var assignedIds = reader.Read<GroupAssignment>()
            .NotDeletedAt()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.AssignmentId);

        // Возвращаем задания, которых нет в группе
        return reader.Read<Assignment>()
            .NotDeletedAt()
            .Where(x => !assignedIds.Contains(x.Id))
            .ToReadOnlyCollectionAsync(cancellationToken);
    }

    Task<GroupAssignment?> IGroupAssignmentReadRepository.GetByIdAsync(int id, CancellationToken cancellationToken)
        => reader.Read<GroupAssignment>()
            .NotDeletedAt()
            .ById(id)
            .SingleOrDefaultAsync(cancellationToken);

    private static Expression<Func<GroupAssignment, GroupAssignmentData>> ToGroupAssignmentDataProjection
        => ga => new GroupAssignmentData
        {
            Id = ga.Id,
            AssignmentId = ga.AssignmentId,
            AssignmentName = ga.Assignment!.Name,
            Color = ga.Color,
            RateType = ga.RateType,
            StartDate = ga.StartDate,
            EndDate = ga.EndDate,
            Order = ga.Order,
        };
}