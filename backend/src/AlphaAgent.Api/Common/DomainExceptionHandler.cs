using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AlphaAgent.Api.Common;

// Translates domain/application exceptions into ProblemDetails responses so
// endpoints can stay free of try/catch plumbing.
internal sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = Map(exception);
        if (problem is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static ProblemDetails? Map(Exception exception) => exception switch
    {
        NotFoundException => Problem(StatusCodes.Status404NotFound, "Resource not found", exception.Message),
        ArgumentException => Problem(StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
        InvalidOperationException => Problem(StatusCodes.Status400BadRequest, "Invalid operation", exception.Message),
        _ => null
    };

    private static ProblemDetails Problem(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };
}
