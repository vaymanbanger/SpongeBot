using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

namespace NgSoftware.SpongeBot.Admin.Web.Filters;

/// <summary>
/// Фильтр для валидации моделей
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class ValidateModelAttribute<TModel> : ActionFilterAttribute
    where TModel : class
{
    private readonly string viewName;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ValidateModelAttribute{TModel}"/>
    /// </summary>
    public ValidateModelAttribute(string viewName)
    {
        this.viewName = viewName;
    }

    /// <summary>
    /// Валидация модели
    /// </summary>
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = CreateViewResult(FindViewModel(context), context.ModelState);
            return;
        }

        var mapper = context.HttpContext.RequestServices.GetRequiredService<IMapper>();
        var validateService = context.HttpContext.RequestServices
            .GetRequiredService<IValidateService>();

        var viewModel = context.ActionArguments.Values
            .FirstOrDefault(a => a is TModel);
        if (viewModel is null)
        {
            await next();
            return;
        }
        var model = mapper.Map<TModel>(viewModel);
        var cancellationToken = context.HttpContext.RequestAborted;

        var validationResult = await validateService.ValidateAsync(model, cancellationToken);
        if (!validationResult.IsValid)
        {
            context.ModelState.AddServerErrors(validationResult.Errors);
            context.Result = CreateViewResult(viewModel, context.ModelState);
            return;
        }

        await next();
    }

    private static object? FindViewModel(ActionExecutingContext context)
    {
        return context.ActionArguments.Values
            .FirstOrDefault(a => a is not null
                && a is not CancellationToken
                && a.GetType().IsClass
                && a.GetType() != typeof(string));
    }

    private ViewResult CreateViewResult(object? model, ModelStateDictionary modelState)
    {
        return new ViewResult
        {
            ViewName = viewName,
            ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), modelState)
            {
                Model = model
            }
        };
    }
}
