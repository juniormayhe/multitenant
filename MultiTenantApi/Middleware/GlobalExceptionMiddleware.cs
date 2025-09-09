using System.Net;
using System.Text.Json;
using MongoDB.Driver;
using MultiTenantApi.Models;
using MultiTenantApi.Services;

namespace MultiTenantApi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex, tenantService);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception, ITenantService tenantService)
    {
        context.Response.ContentType = "application/problem+json";

        var (problemType, statusCode, title, detail) = exception switch
        {
            UnauthorizedAccessException => (
                ProblemTypes.Unauthorized,
                HttpStatusCode.Unauthorized,
                ProblemTypes.GetTitle(ProblemTypes.Unauthorized),
                exception.Message
            ),
            ArgumentNullException => (
                ProblemTypes.BadRequest,
                HttpStatusCode.BadRequest,
                ProblemTypes.GetTitle(ProblemTypes.BadRequest),
                "Required parameter is missing"
            ),
            ArgumentException => (
                ProblemTypes.BadRequest,
                HttpStatusCode.BadRequest,
                ProblemTypes.GetTitle(ProblemTypes.BadRequest),
                exception.Message
            ),
            InvalidOperationException when exception.Message.Contains("tenant") => (
                ProblemTypes.TenantRequired,
                HttpStatusCode.BadRequest,
                ProblemTypes.GetTitle(ProblemTypes.TenantRequired),
                exception.Message
            ),
            InvalidOperationException => (
                ProblemTypes.BadRequest,
                HttpStatusCode.BadRequest,
                ProblemTypes.GetTitle(ProblemTypes.BadRequest),
                exception.Message
            ),
            KeyNotFoundException => (
                ProblemTypes.ResourceNotFound,
                HttpStatusCode.NotFound,
                ProblemTypes.GetTitle(ProblemTypes.ResourceNotFound),
                exception.Message
            ),
            MongoConnectionException => (
                ProblemTypes.DatabaseConnectionError,
                HttpStatusCode.ServiceUnavailable,
                ProblemTypes.GetTitle(ProblemTypes.DatabaseConnectionError),
                _environment.IsDevelopment() ? $"Database connection failed: {exception.Message}" : "Service temporarily unavailable. Please try again later."
            ),
            MongoException => (
                ProblemTypes.DatabaseOperationFailed,
                HttpStatusCode.InternalServerError,
                ProblemTypes.GetTitle(ProblemTypes.DatabaseOperationFailed),
                _environment.IsDevelopment() ? $"Database operation failed: {exception.Message}" : "An error occurred processing your request. Please try again."
            ),
            TimeoutException => (
                ProblemTypes.DatabaseTimeout,
                HttpStatusCode.RequestTimeout,
                ProblemTypes.GetTitle(ProblemTypes.DatabaseTimeout),
                "The operation timed out. Please try again."
            ),
            _ => (
                ProblemTypes.InternalServerError,
                HttpStatusCode.InternalServerError,
                ProblemTypes.GetTitle(ProblemTypes.InternalServerError),
                _environment.IsDevelopment() ? exception.Message : "An unexpected error occurred. Please contact support if the problem persists."
            )
        };

        context.Response.StatusCode = (int)statusCode;

        var instance = context.Request.Path.Value;
        
        var problemDetails = ApiProblemDetails.Create(
            type: problemType,
            title: title,
            status: (int)statusCode,
            detail: detail,
            instance: instance,
            tenantId: _environment.IsDevelopment() ? tenantService.GetCurrentTenant() : null,
            traceId: context.TraceIdentifier
        );

        // Add inner exception details in development environment
        if (_logger.IsEnabled(LogLevel.Debug) && exception.InnerException != null)
        {
            problemDetails.InnerException = exception.InnerException.Message;
        }

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var jsonResponse = JsonSerializer.Serialize(problemDetails, jsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }
}