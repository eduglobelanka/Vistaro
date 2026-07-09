using System.Net;
using System.Text.Json;
using FluentValidation;
using Vistro.Application.Common;

namespace Vistro.Api.Middleware;

public sealed class ApiExceptionMiddleware(
    RequestDelegate next,
    ILogger<ApiExceptionMiddleware> logger,
    IWebHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (UnauthorizedAccessException exception)
        {
            await WriteErrorAsync(context, HttpStatusCode.Unauthorized, exception.Message);
        }
        catch (ValidationException exception)
        {
            await WriteErrorAsync(
                context,
                HttpStatusCode.BadRequest,
                "Validation failed.",
                exception.Errors.Select(error => error.ErrorMessage).ToArray());
        }
        catch (InvalidOperationException exception)
        {
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled API exception.");
            var message = environment.IsProduction()
                ? exception.Message
                : "An unexpected error occurred.";
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, message);
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message,
        IReadOnlyCollection<string>? errors = null)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(ApiResponse<object>.Failure(message, errors));

        await context.Response.WriteAsync(payload);
    }
}
