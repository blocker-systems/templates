using BlockerSystems.Results.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlockerSystems.Results.Handlers;

public class ProblemExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ProblemExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not (ProblemException or ValidationProblemException))
            return true;

        var extensions = new Dictionary<string, object?>();
        var validation = exception as ValidationProblemException;
        if (validation != null)
            extensions["errors"] = validation.Errors;

        var problem = new ProblemDetails
        {
            Status = validation is not null
                ? StatusCodes.Status422UnprocessableEntity
                : StatusCodes.Status400BadRequest,
            Detail = exception.Message,
            Extensions = extensions
        };

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
            });
    }
}
