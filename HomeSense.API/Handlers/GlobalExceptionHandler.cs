using System.Data;
using HomeSense.Handlers.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace HomeSense.Handlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, responseMessage) = exception switch
        {
            BadHttpRequestException => (StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            DuplicateNameException => (StatusCodes.Status409Conflict, exception.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error occured")
        };

        httpContext.Response.StatusCode = statusCode;

        var response = new
        {
            success = false,
            message = responseMessage
        };

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}