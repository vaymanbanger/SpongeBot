using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="IGroupWriteRepository"/>
public class GroupWriteRepository : BaseWriteRepository<Group>,
    IGroupWriteRepository,
    IAdminRepositoriesAnchor
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupWriteRepository"/>
    /// </summary>
    public GroupWriteRepository(IDbWriterContext writerContext)
        : base(writerContext)
    {
    }
}
