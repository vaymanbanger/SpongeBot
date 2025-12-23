using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IAssignmentReadRepository"/>
public class AssignmentReadRepository(IReader reader) : IAssignmentReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<AssignmentTableModel>> IAssignmentReadRepository.GetAll(CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .NotDeletedAt()
            .OrderBy(x => x.Name)
            .Select(TableModel())
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<Assignment?> IAssignmentReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .NotDeletedAt()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    Task<IReadOnlyCollection<AssignmentTableModel>> IAssignmentReadRepository.GetByNameAndStatus(AssignmentFilter filter,
        CancellationToken cancellationToken)
        => reader.Read<Assignment>()
            .Where(x => filter.WithDeleted
                        ? x.DeletedAt != null // только удаленные
                        : x.DeletedAt == null) // только активные
            .OrderBy(x => x.Name)
            .Where(x => x.Name.Contains(filter.Name))
            .Select(TableModel())
            .ToReadOnlyCollectionAsync(cancellationToken);

    private static Expression<Func<Assignment, AssignmentTableModel>> TableModel()
        => x => new AssignmentTableModel
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description
        };
}
