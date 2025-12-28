using FluentValidation.Results;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Common.Core.Contracts.Models;
using NgSoftware.SpongeBot.Common.Core.Implementations;

namespace NgSoftware.SpongeBot.Admin.Services.Validation;

/// <inheritdoc cref="ValidateService"/>
public class AdminValidateService : ValidateService, IAdminValidateService, IAdminServicesAnchor
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AdminValidateService"/>
    /// </summary>
    public AdminValidateService(IEnumerable<IAdminValidator> validators) : base(validators) { }

    /// <inheritdoc />
    protected override Task ErrorsHandle(IEnumerable<ValidationFailure> validationFailures)
    {
        var errors = validationFailures.Select(x
            => new InvalidateItemModel(x.PropertyName,
                x.ErrorMessage));
        throw new SpongeBotValidationException(errors.ToList());
    }
}
