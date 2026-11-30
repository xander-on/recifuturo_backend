using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace Api.Modules.Shared.Application.Exceptions;

public record ErrorResponse(
    bool Error,
    string Title,
    string[] Details,
    int Status
);

public class CustomExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken ct
    )
    {
        var (status, title, details) = exception switch
        {
            ValidationException v => (
                StatusCodes.Status400BadRequest,
                "One or more validation errors occurred.",
                v.Errors.Select(e => e.ErrorMessage).ToArray()
            ),

            BadRequestException e => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                new[] { e.Message }
            ),

            ConflictException e => (
                StatusCodes.Status409Conflict,
                "Conflict",
                new[] { e.Message }
            ),

            KeyNotFoundException e => (
                StatusCodes.Status404NotFound,
                "Not Found",
                new[] { e.Message }
            ),

            UnauthorizedAccessException e => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                new[] {e.Message}
            ),

            _ => (0, string.Empty, Array.Empty<string>())
        };

        if (status == 0)
            return false;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ErrorResponse(true, title, details, status),
            ct
        );

        return true;
    }
}
