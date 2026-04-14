using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IAssignmentReadRepository"/>
public class AssignmentReadRepository(IReader reader) : IAssignmentReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<AssignmentTableModel>> IAssignmentReadRepository.GetAll(AssignmentFilter filter,
        CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .OnlyDeleted(filter.OnlyDeleted)
            .OrderBy(x => x.Name)
            .Where(x => x.Name.Contains(filter.Name))
            .Select(TableModel())
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<Assignment?> IAssignmentReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    Task<bool> IAssignmentReadRepository.IsNameBusyAsync(string name, int id, CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .AnyAsync(x => x.Name.ToUpper() == name.ToUpper() && x.Id != id, cancellationToken);

    Task<IReadOnlyCollection<GroupAssignmentData>> IAssignmentReadRepository.GetGroupAssignmentsDataAsync(int groupId, CancellationToken cancellationToken)
        => reader.Read<GroupAssignment>()
            .Where(x => x.GroupId == groupId)
            .OrderBy(x => x.Order)
            .Select(ToGroupAssignmentDataProjection)
            .ToReadOnlyCollectionAsync(cancellationToken);

    private static Expression<Func<Assignment, AssignmentTableModel>> TableModel()
        => x => new AssignmentTableModel
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            VerifierIds = x.VerifierIds
        };

    private static Expression<Func<GroupAssignment, GroupAssignmentData>> ToGroupAssignmentDataProjection
        => ga => new GroupAssignmentData
        {
            Id = ga.Id,
            AssignmentId = ga.AssignmentId,
            AssignmentName = ga.Assignment!.Name,
            Color = ga.Color,
            GradeType = ga.GradeType,
            StartDate = ga.StartDate,
            EndDate = ga.EndDate,
            Order = ga.Order,
        };
}
