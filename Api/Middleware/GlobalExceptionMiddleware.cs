using ECommerce.Application.Common.Models;
using ECommerce.Domain.Exceptions;
using System.Text.Json;

namespace Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, response) = exception switch
        {
            ECommerce.Application.Common.Exceptions.ValidationException vex =>
                (StatusCodes.Status400BadRequest,
                 ApiResponse.Fail("Validation failed.", vex.Errors.Select(e => e.ErrorMessage).ToList())),

            NotFoundException nex =>
                (StatusCodes.Status404NotFound,
                 ApiResponse.Fail(nex.Message)),

            BusinessRuleViolationException bex =>
                (StatusCodes.Status422UnprocessableEntity,
                 ApiResponse.Fail(bex.Message)),

            DomainException dex =>
                (StatusCodes.Status422UnprocessableEntity,
                 ApiResponse.Fail(dex.Message)),

            UnauthorizedAccessException =>
                (StatusCodes.Status401Unauthorized,
                 ApiResponse.Fail("Unauthorized.")),

            ForbiddenAccessException =>
                (StatusCodes.Status403Forbidden,
                 ApiResponse.Fail("Forbidden.")),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 ApiResponse.Fail("An unexpected error occurred."))
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
