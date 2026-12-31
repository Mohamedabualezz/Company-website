using System.Net;
using System.Text.Json;
using Invox.API.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Invox.API.Middleware;

/// <summary>
/// Intercepts unhandled exceptions globally, writes diagnostic logs, and returns structured RFC 7807 problem details.
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred while processing request {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            return Task.CompletedTask;
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var isAr = ApiLocalizer.IsArabic(context);
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = isAr ? "حدث خطأ غير متوقع" : "An unexpected error occurred",
            Detail = _environment.IsDevelopment()
                ? exception.Message
                : (isAr ? "حدث خطأ غير متوقع في الخادم. يرجى المحاولة لاحقاً." : "An unexpected server error occurred. Please try again later."),
            Instance = context.Request.Path
        };
        problemDetails.Extensions["traceId"] = System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier;

        var responseJson = JsonSerializer.Serialize(problemDetails);
        return context.Response.WriteAsync(responseJson);
    }
}
