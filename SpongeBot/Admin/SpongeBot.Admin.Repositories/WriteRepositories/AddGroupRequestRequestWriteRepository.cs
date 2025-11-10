using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="IAddGroupRequestWriteRepository" />
public class AddGroupRequestWriteRepository : BaseWriteRepository<AddGroupRequest>, IAdminRepositoriesAnchor, IAddGroupRequestWriteRepository
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="AddGroupRequestWriteRepository"/>
    /// </summary>
    /// <param name="writerContext"></param>
    public AddGroupRequestWriteRepository(IDbWriterContext writerContext) : base(writerContext) { }
}
