using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="IGroupAssignmentWriteRepository"/>
public class GroupAssignmentWriteRepository : BaseWriteRepository<GroupAssignment>, IAdminRepositoriesAnchor, IGroupAssignmentWriteRepository
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="GroupAssignmentWriteRepository"/>
    /// </summary>
    /// <param name="writerContext"></param>
    public GroupAssignmentWriteRepository(IDbWriterContext writerContext) : base(writerContext) { }
}