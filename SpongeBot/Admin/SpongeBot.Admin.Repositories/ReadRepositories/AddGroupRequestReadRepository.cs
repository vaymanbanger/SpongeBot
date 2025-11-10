using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IAddGroupRequestReadRepository"/>
public class AddGroupRequestReadRepository(IReader reader) : IAddGroupRequestReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<AddGroupRequestTableModel>> IAddGroupRequestReadRepository.GetAll(CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .Select(TableModel())
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<IReadOnlyCollection<AddGroupRequestTableModel>> IAddGroupRequestReadRepository.GetByName(string name, CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .Select(TableModel())
            .Where(x => x.Name == name)
            .ToReadOnlyCollectionAsync(cancellationToken);

    Task<AddGroupRequest?> IAddGroupRequestReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    private static Expression<Func<AddGroupRequest, AddGroupRequestTableModel>> TableModel() => x => new()
    {
        Name = x.Name,
        Description = x.Description,
        LearnersCount = x.Learners.Count(c => c == '\n')
    };
}
