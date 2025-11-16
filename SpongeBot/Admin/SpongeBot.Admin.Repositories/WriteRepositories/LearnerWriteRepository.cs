using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <inheritdoc cref="ILearnerWriteRepository"/>
public class LearnerWriteRepository : BaseWriteRepository<Learner>,
    ILearnerWriteRepository,
    IAdminRepositoriesAnchor
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerWriteRepository"/>
    /// </summary>
    public LearnerWriteRepository(IDbWriterContext writerContext)
        : base(writerContext)
    {
    }
}
