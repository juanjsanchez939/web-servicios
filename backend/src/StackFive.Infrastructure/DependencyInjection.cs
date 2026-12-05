using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackFive.Application.Common.Interfaces;
using StackFive.Infrastructure.Email;
using StackFive.Infrastructure.Persistence;
using StackFive.Infrastructure.Persistence.Repositories;

namespace StackFive.Infrastructure;

public static class DependencyInjection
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

        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>("postgresql");

        return services;
    }
}
