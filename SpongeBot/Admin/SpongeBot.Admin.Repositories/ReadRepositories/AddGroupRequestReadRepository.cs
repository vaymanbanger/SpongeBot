using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;

/// <inheritdoc cref="IAddGroupRequestReadRepository"/>
public class AddGroupRequestReadRepository(IReader reader) : IAddGroupRequestReadRepository, IAdminRepositoriesAnchor
{
    Task<IReadOnlyCollection<AddGroupRequestTableModel>> IAddGroupRequestReadRepository.GetAll(AddGroupRequestFilter filter,
        CancellationToken cancellationToken)
    {
        return reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .OrderBy(x => x.Name)
            .Where(x => x.Name.Contains(filter.Name))
            .Select(TableModel())
            .ToReadOnlyCollectionAsync(cancellationToken);

    }

    Task<AddGroupRequest?> IAddGroupRequestReadRepository.GetByName(string name, CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .SingleOrDefaultAsync(x => x.Name == name, cancellationToken);

    Task<AddGroupRequest?> IAddGroupRequestReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    private static Expression<Func<AddGroupRequest, AddGroupRequestTableModel>> TableModel()
        => x => new()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            LearnersCount = x.LearnersCount,
        };
}
