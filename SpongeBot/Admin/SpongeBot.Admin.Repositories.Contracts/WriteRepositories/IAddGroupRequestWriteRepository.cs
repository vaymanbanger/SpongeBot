using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Common.Repositories.Contracts;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.WriteRepositories;

/// <summary>
/// Репозиторий на запись <see cref="AddGroupRequest"/>
/// </summary>
public interface IAddGroupRequestWriteRepository : IDbWriter<AddGroupRequest>;
