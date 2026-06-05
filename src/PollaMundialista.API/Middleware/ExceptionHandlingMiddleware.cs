using System.Net;
using System.Text.Json;
using PollaMundialista.Application.Common.Exceptions;
using PollaMundialista.Domain.Exceptions;

namespace PollaMundialista.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/problem+json";

        var (status, payload) = ex switch
        {
            ValidationException v => (
                HttpStatusCode.BadRequest,
                (object)new { type = "validation", title = "Validation failed.", status = 400, errors = v.Errors }),
            NotFoundException n => (
                HttpStatusCode.NotFound,
                new { type = "not_found", title = n.Message, status = 404 }),
            ForbiddenException f => (
                HttpStatusCode.Forbidden,
                new { type = "forbidden", title = f.Message, status = 403 }),
            UnauthorizedAccessException u => (
                HttpStatusCode.Unauthorized,
                new { type = "unauthorized", title = u.Message, status = 401 }),
            DomainException d => (
                HttpStatusCode.BadRequest,
                new { type = "domain", title = d.Message, status = 400 }),
            _ => Default(ex)
        };

        context.Response.StatusCode = (int)status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private (HttpStatusCode, object) Default(Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception");
        return (HttpStatusCode.InternalServerError,
            new { type = "server_error", title = "An unexpected error occurred.", status = 500 });
    }
}
