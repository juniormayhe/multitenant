using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace MultiTenantApi.Models;

public class ApiProblemDetails : ProblemDetails
{
    [JsonPropertyName("tenantId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TenantId { get; set; }

    [JsonPropertyName("traceId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Errors { get; set; }

    [JsonPropertyName("innerException")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InnerException { get; set; }

    public static ApiProblemDetails Create(
        string type,
        string title,
        int status,
        string? detail = null,
        string? instance = null,
        string? tenantId = null,
        string? traceId = null)
    {
        return new ApiProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = instance,
            TenantId = tenantId,
            TraceId = traceId,
            Timestamp = DateTime.UtcNow
        };
    }

    public static ApiProblemDetails CreateValidationProblem(
        IDictionary<string, string[]> errors,
        string? instance = null,
        string? tenantId = null,
        string? traceId = null)
    {
        return new ApiProblemDetails
        {
            Type = ProblemTypes.ValidationError,
            Title = "One or more validation errors occurred.",
            Status = 400,
            Instance = instance,
            TenantId = tenantId,
            TraceId = traceId,
            Errors = errors,
            Timestamp = DateTime.UtcNow
        };
    }
}