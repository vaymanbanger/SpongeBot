using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="IAssignmentWriteRepository"/>
public class AssignmentWriteRepository : BaseWriteRepository<Assignment>, IAdminRepositoriesAnchor, IAssignmentWriteRepository
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="AssignmentWriteRepository"/>
    /// </summary>
    /// <param name="writerContext"></param>
    public AssignmentWriteRepository(IDbWriterContext writerContext) : base(writerContext) { }
}
