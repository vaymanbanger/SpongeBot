using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Common.Core.Implementations;

namespace NgSoftware.SpongeBot.Admin.Services.Validation;

/// <inheritdoc cref="ValidateService"/>
public class AdminValidateService : ValidateService, IAdminValidateService, IAdminServicesAnchor
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AdminValidateService"/>
    /// </summary>
    public AdminValidateService(IEnumerable<IAdminValidator> validators) : base(validators) { }
}
