using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Common.Repositories.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;

/// <summary>
/// Репозиторий на запись <see cref="Learner"/>
/// </summary>
public interface ILearnerWriteRepository : IDbWriter<Learner>;
