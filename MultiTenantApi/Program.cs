using MultiTenantApi.Configuration;
using MultiTenantApi.Infrastructure;
using MultiTenantApi.Middleware;
using MultiTenantApi.Models;
using MultiTenantApi.Repositories;
using MultiTenantApi.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.Configure<TenantSettings>(
    builder.Configuration.GetSection(TenantSettings.SectionName));

// Add services
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

builder.Services.AddCustomProblemDetails();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Multi-Tenant API", Version = "v1" });
    c.AddSecurityDefinition("TenantId", new()
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "tenantId",
        Description = "Tenant identifier for database routing"
    });
});

// Register tenant services
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IMongoDbConnectionFactory, MongoDbConnectionFactory>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(MongoRepository<>));
builder.Services.AddScoped<IRepository<Document>>(provider => 
{
    var connectionFactory = provider.GetRequiredService<IMongoDbConnectionFactory>();
    var logger = provider.GetRequiredService<ILogger<MongoRepository<Document>>>();
    return new MongoRepository<Document>(connectionFactory, logger, "documents");
});

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck("api", () => HealthCheckResult.Healthy("API is running"))
    .AddCheck<TenantHealthCheck>("tenant-databases", tags: ["database", "tenant"]);

// CORS (if needed)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger for API documentation access
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Multi-Tenant API v1");
    c.RoutePrefix = "";
});

// Global exception handling
app.UseMiddleware<GlobalExceptionMiddleware>();

// CORS
app.UseCors();

// Custom middleware
app.UseMiddleware<TenantResolutionMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthorization();

app.MapControllers();
app.MapHealthCheckEndpoints();


app.Run();