using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Infrastructure;

/// <summary>
/// Outermost middleware: catches unhandled exceptions and returns a consistent JSON body
/// <c>{"error":"..."}</c> (Activity 3) while keeping the host process stable.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            try
            {
                logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

                var (status, errorMessage) = MapException(exception);

                if (context.Response.HasStarted)
                {
                    logger.LogWarning("Response already started; cannot write error JSON body.");
                    return;
                }

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json";
                var body = new ApiErrorResponse(
                    environment.IsDevelopment() && status == StatusCodes.Status500InternalServerError
                        ? exception.ToString()
                        : errorMessage);

                await context.Response.WriteAsJsonAsync(body);
            }
            catch (Exception inner)
            {
                logger.LogCritical(inner, "Exception while handling another exception.");
                throw;
            }
        }
    }

    private static (int Status, string Error) MapException(Exception exception)
    {
        return exception switch
        {
            DuplicateEmailException dup => (StatusCodes.Status409Conflict, dup.Message),
            ArgumentOutOfRangeException or ArgumentException => (
                StatusCodes.Status400BadRequest,
                exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal server error.")
        };
    }
}
