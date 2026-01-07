using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Базовый контроллер
/// </summary>
public abstract class BaseController(IMapper mapper, IValidateService validateService) : Controller
{
    /// <summary>
    /// Серверная валидация моделей, которые Mapped
    /// </summary>
    protected async Task<IActionResult?> ValidateMappedModel<TViewModel, TDtoModel>(
        TViewModel viewModel,
        string viewName,
        CancellationToken cancellationToken)
        where TDtoModel : class
    {
        var model = mapper.Map<TDtoModel>(viewModel);
        var validationResult = await validateService.ValidateAsync(model, cancellationToken);
        if (validationResult.IsValid)
        {
            return null;
        }

        ModelState.AddServerErrors(validationResult.Errors);
        return View(viewName, viewModel);
    }
}
