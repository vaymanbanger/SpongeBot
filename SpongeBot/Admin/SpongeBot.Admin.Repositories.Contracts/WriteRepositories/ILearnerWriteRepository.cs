using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Common.Repositories.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;

/// <summary>
/// Репозиторий записи сущности <see cref="ILearnerWriteRepository"/>
/// </summary>
public interface ILearnerWriteRepository : IDbWriter<Learner>;
