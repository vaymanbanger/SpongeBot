using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;
using NgSoftware.SpongeBot.Common.Repositories;
using NgSoftware.SpongeBot.Context.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;

/// <summary>
/// Репозиторий на запись <see cref="Learner"/>
/// </summary>
public class LearnerWriteRepository(IDbWriterContext writerContext) : BaseWriteRepository<Learner>(writerContext),
    ILearnerWriteRepository,
    IAdminRepositoriesAnchor;
