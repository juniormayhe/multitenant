namespace MultiTenantApi.Models;

public static class ProblemTypes
{
    public const string BaseUri = "https://api.multitenant.com/problems";

    // General errors
    public const string InternalServerError = $"{BaseUri}/internal-server-error";
    public const string ValidationError = $"{BaseUri}/validation-error";
    public const string NotFound = $"{BaseUri}/not-found";
    public const string BadRequest = $"{BaseUri}/bad-request";
    public const string Unauthorized = $"{BaseUri}/unauthorized";
    public const string Forbidden = $"{BaseUri}/forbidden";

    // Tenant-specific errors
    public const string TenantNotFound = $"{BaseUri}/tenant-not-found";
    public const string TenantInactive = $"{BaseUri}/tenant-inactive";
    public const string TenantRequired = $"{BaseUri}/tenant-required";
    public const string InvalidTenant = $"{BaseUri}/invalid-tenant";

    // Database errors
    public const string DatabaseConnectionError = $"{BaseUri}/database-connection-error";
    public const string DatabaseOperationFailed = $"{BaseUri}/database-operation-failed";
    public const string DatabaseTimeout = $"{BaseUri}/database-timeout";

    // Resource errors
    public const string ResourceNotFound = $"{BaseUri}/resource-not-found";
    public const string ResourceConflict = $"{BaseUri}/resource-conflict";
    public const string ResourceLocked = $"{BaseUri}/resource-locked";

    // Authentication and Authorization
    public const string AuthenticationRequired = $"{BaseUri}/authentication-required";
    public const string InvalidCredentials = $"{BaseUri}/invalid-credentials";
    public const string TokenExpired = $"{BaseUri}/token-expired";
    public const string InsufficientPermissions = $"{BaseUri}/insufficient-permissions";

    public static string GetTitle(string problemType)
    {
        return problemType switch
        {
            InternalServerError => "An internal server error occurred",
            ValidationError => "Validation failed",
            NotFound => "Resource not found",
            BadRequest => "Invalid request",
            Unauthorized => "Unauthorized access",
            Forbidden => "Access forbidden",
            TenantNotFound => "Tenant not found",
            TenantInactive => "Tenant is inactive",
            TenantRequired => "Tenant identifier is required",
            InvalidTenant => "Invalid tenant identifier",
            DatabaseConnectionError => "Database connection failed",
            DatabaseOperationFailed => "Database operation failed",
            DatabaseTimeout => "Database operation timed out",
            ResourceNotFound => "The requested resource was not found",
            ResourceConflict => "Resource conflict occurred",
            ResourceLocked => "Resource is locked",
            AuthenticationRequired => "Authentication is required",
            InvalidCredentials => "Invalid credentials provided",
            TokenExpired => "Authentication token has expired",
            InsufficientPermissions => "Insufficient permissions to perform this action",
            _ => "An error occurred"
        };
    }
}