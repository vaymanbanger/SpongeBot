using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

namespace NgSoftware.SpongeBot.Admin.Web.Filters;

/// <summary>
/// Фильтр исключений домена SpongeBot — маппит доменные исключения в HTTP-статусы
/// </summary>
public class SpongeBotExceptionFilter : IExceptionFilter
{
    /// <inheritdoc />
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is SpongeBotNotFoundException)
        {
            context.Result = new NotFoundResult();
            context.ExceptionHandled = true;
        }
        else if (context.Exception is SpongeBotValidationException validationException)
        {
            var errors = validationException.Errors
                .Select(e => new { field = e.Field, message = e.Message })
                .ToList();
            context.Result = new BadRequestObjectResult(errors);
            context.ExceptionHandled = true;
        }
    }
}