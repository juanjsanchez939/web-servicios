using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackFive.Application.Common.Interfaces;
using StackFive.Infrastructure.Email;
using StackFive.Infrastructure.Persistence;
using StackFive.Infrastructure.Persistence.Repositories;
using StackFive.Infrastructure.Persistence.Seed;
using StackFive.Infrastructure.Security;

namespace StackFive.Infrastructure;

public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<INewsletterRepository, NewsletterRepository>();
        services.AddScoped<IBlogRepository, BlogRepository>();
        services.AddScoped<IServiceCatalogRepository, ServiceCatalogRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IAdminUserRepository, AdminUserRepository>();
        services.AddScoped<BlogSeeder>();
        services.AddScoped<CatalogSeeder>();
        services.AddScoped<AdminUserSeeder>();

        var emailSection = configuration.GetSection(EmailOptions.SectionName);
        var emailOptions = new EmailOptions
        {
            Enabled = !bool.TryParse(emailSection["Enabled"], out var enabled) || enabled,
            SmtpHost = emailSection["SmtpHost"] ?? "localhost",
            SmtpPort = int.TryParse(emailSection["SmtpPort"], out var port) ? port : 1025,
            UseSsl = bool.TryParse(emailSection["UseSsl"], out var useSsl) && useSsl,
            Username = emailSection["Username"],
            Password = emailSection["Password"],
            FromAddress = emailSection["FromAddress"] ?? "no-reply@stack-five.dev",
            FromName = emailSection["FromName"] ?? "Stack-Five Web",
            NotificationRecipient = emailSection["NotificationRecipient"] ?? "hola@stack-five.dev",
        };
        services.AddSingleton(Options.Create(emailOptions));
        services.AddScoped<IEmailService, SmtpEmailService>();

        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        var jwtOptions = new JwtOptions
        {
            Issuer = jwtSection["Issuer"] ?? "StackFive.Api",
            Audience = jwtSection["Audience"] ?? "StackFive.Admin",
            SecretKey = jwtSection["SecretKey"] ?? string.Empty,
            ExpirationMinutes = int.TryParse(jwtSection["ExpirationMinutes"], out var mins) ? mins : 60,
        };
        services.AddSingleton(Options.Create(jwtOptions));
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("postgresql");

        return services;
    }

    public static async Task SeedDevelopmentDataAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DevelopmentSeeder");

        try
        {
            await scope.ServiceProvider.GetRequiredService<BlogSeeder>().SeedAsync(cancellationToken);
            await scope.ServiceProvider.GetRequiredService<CatalogSeeder>().SeedAsync(cancellationToken);
            await scope.ServiceProvider.GetRequiredService<AdminUserSeeder>().SeedAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            LogSeedSkipped(logger, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No se pudo ejecutar la siembra inicial en desarrollo (¿base de datos levantada y migrada?)")]
    private static partial void LogSeedSkipped(ILogger logger, Exception exception);
}
