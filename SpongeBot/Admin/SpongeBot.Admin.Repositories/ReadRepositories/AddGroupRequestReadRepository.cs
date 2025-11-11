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
    async Task<IReadOnlyCollection<AddGroupRequestTableModel>> IAddGroupRequestReadRepository.GetAll(CancellationToken cancellationToken)
    {
        var requests = await reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return requests.Select(TableModel).ToList();
    }

    async Task<IReadOnlyCollection<AddGroupRequestTableModel>> IAddGroupRequestReadRepository.GetByName(string name, CancellationToken cancellationToken)
    {
        var requests = await reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .Where(x => x.Name.Contains(name))
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return requests.Select(TableModel).ToList();
    }

    Task<AddGroupRequest?> IAddGroupRequestReadRepository.GetById(int id, CancellationToken cancellationToken)
        => reader.Read<AddGroupRequest>()
            .NotDeletedAt()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    private static AddGroupRequestTableModel TableModel(AddGroupRequest x)
    {
        return new()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            LearnersCount = x.Learners.Split('\n')
                .Count(string.IsNullOrWhiteSpace)
        };
    }
}
