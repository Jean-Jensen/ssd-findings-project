using System.ComponentModel.DataAnnotations;
using System.Security.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Middleware;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Only messages from exceptions we throw on purpose go back to the client.
        // Anything else (e.g. EF/Npgsql errors) gets a generic message, so database
        // type, error codes and constraint names never leak. Full detail stays in the log.
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            AuthenticationException => (StatusCodes.Status401Unauthorized, "Unauthorized."),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", httpContext.TraceIdentifier);
        else
            logger.LogInformation(exception, "Request failed with {Status}. TraceId: {TraceId}",
                status, httpContext.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Title = title,
            Status = status,
            Extensions = { ["traceId"] = httpContext.TraceIdentifier }
        };

        httpContext.Response.StatusCode = status;

        await httpContext.Response
            .WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
