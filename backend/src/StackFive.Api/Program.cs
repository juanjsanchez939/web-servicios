using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StackFive.Api.Middlewares;
using StackFive.Application;
using StackFive.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? ["http://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtSection = builder.Configuration.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"] ?? string.Empty;
        var issuer = jwtSection["Issuer"] ?? "StackFive.Api";
        var audience = jwtSection["Audience"] ?? "StackFive.Admin";

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = string.IsNullOrWhiteSpace(secretKey)
                ? null
                : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Se requiere autenticación para acceder a este recurso.",
                    Type = "https://httpstatuses.com/401",
                    Instance = context.Request.Path,
                };
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json; charset=utf-8");
            },
            OnForbidden = async context =>
            {
                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "No tienes permisos suficientes para realizar esta acción.",
                    Type = "https://httpstatuses.com/403",
                    Instance = context.Request.Path,
                };
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json; charset=utf-8");
            },
        };
    });

builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
    .AddPolicy("EditorOrAdmin", policy => policy.RequireRole("Admin", "Editor"));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Demasiadas solicitudes. Intenta de nuevo en unos minutos.",
            Type = "https://httpstatuses.com/429",
            Instance = context.HttpContext.Request.Path,
        };

        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json; charset=utf-8",
            cancellationToken: cancellationToken);
    };

    options.AddPolicy("public", httpContext => CreateFixedWindow(httpContext, "PublicPermitLimit", "PublicWindowSeconds", 30, 60));
    options.AddPolicy("contact", httpContext => CreateFixedWindow(httpContext, "ContactPermitLimit", "ContactWindowSeconds", 5, 60));
    options.AddPolicy("newsletter", httpContext => CreateFixedWindow(httpContext, "NewsletterPermitLimit", "NewsletterWindowSeconds", 10, 60));
    options.AddPolicy("auth", httpContext => CreateFixedWindow(httpContext, "AuthPermitLimit", "AuthWindowSeconds", 10, 60));
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    await app.Services.SeedDevelopmentDataAsync();
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "StackFive API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static RateLimitPartition<string> CreateFixedWindow(
    HttpContext httpContext,
    string limitKey,
    string windowKey,
    int defaultLimit,
    int defaultWindowSeconds)
{
    var config = httpContext.RequestServices.GetRequiredService<IConfiguration>();
    var limit = config.GetValue($"RateLimiting:{limitKey}", defaultLimit);
    var window = config.GetValue($"RateLimiting:{windowKey}", defaultWindowSeconds);

    return RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = TimeSpan.FromSeconds(window),
            QueueLimit = 0,
        });
}

public partial class Program;
