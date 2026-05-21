using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="IAssignmentResultWriteRepository"/>
public class AssignmentResultWriteRepository : BaseWriteRepository<AssignmentResult>, IAssignmentResultWriteRepository, IAdminRepositoriesAnchor
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentResultWriteRepository"/>
    /// </summary>
    public AssignmentResultWriteRepository(IDbWriterContext writerContext) : base(writerContext) { }
}
