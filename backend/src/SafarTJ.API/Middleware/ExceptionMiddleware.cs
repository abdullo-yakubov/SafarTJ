using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ctx, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext ctx, Exception ex)
    {
        ctx.Response.ContentType = "application/problem+json";

        var problem = ex switch
        {
            FluentValidation.ValidationException fvEx => new ProblemDetails
            {
                Type = "https://safartj.com/errors/validation",
                Title = "Validation failed",
                Status = 400,
                Detail = "One or more fields are invalid.",
                Extensions = { ["errors"] = fvEx.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()) }
            },
            Domain.Exceptions.ValidationException dvEx => new ProblemDetails
            {
                Type = "https://safartj.com/errors/validation",
                Title = "Validation failed",
                Status = 400,
                Detail = dvEx.Message,
                Extensions = { ["errors"] = dvEx.Errors }
            },
            NotFoundException nfe => new ProblemDetails
            {
                Type = "https://safartj.com/errors/not-found",
                Title = "Not Found",
                Status = 404,
                Detail = nfe.Message
            },
            ConflictException ce => new ProblemDetails
            {
                Type = "https://safartj.com/errors/conflict",
                Title = "Conflict",
                Status = 409,
                Detail = ce.Message
            },
            ForbiddenException fe => new ProblemDetails
            {
                Type = "https://safartj.com/errors/forbidden",
                Title = "Forbidden",
                Status = 403,
                Detail = fe.Message
            },
            BusinessRuleException bre => new ProblemDetails
            {
                Type = "https://safartj.com/errors/business-rule",
                Title = "Business Rule Violation",
                Status = 422,
                Detail = bre.Message
            },
            UnauthorizedAccessException uae => new ProblemDetails
            {
                Type = "https://safartj.com/errors/unauthorized",
                Title = "Unauthorized",
                Status = 401,
                Detail = uae.Message
            },
            _ => new ProblemDetails
            {
                Type = "https://safartj.com/errors/internal",
                Title = "Internal Server Error",
                Status = 500,
                Detail = "An unexpected error occurred."
            }
        };

        if (ex is not NotFoundException and not ConflictException and not ForbiddenException
            and not BusinessRuleException and not Domain.Exceptions.ValidationException
            and not FluentValidation.ValidationException and not UnauthorizedAccessException)
        {
            _logger.LogError(ex, "Unhandled exception");
        }

        problem.Extensions["traceId"] = ctx.TraceIdentifier;
        ctx.Response.StatusCode = problem.Status ?? 500;

        await ctx.Response.WriteAsync(JsonSerializer.Serialize(problem,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
