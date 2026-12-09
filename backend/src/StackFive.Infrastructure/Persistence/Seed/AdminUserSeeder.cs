using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using StackFive.Domain.Enums;

namespace StackFive.Infrastructure.Persistence.Seed;

public sealed partial class AdminUserSeeder(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IConfiguration configuration,
    ILogger<AdminUserSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existing = (await dbContext.AdminUsers
                .AsNoTracking()
                .Select(u => u.Email)
                .ToListAsync(cancellationToken))
            .Select(e => e.Value)
            .ToHashSet(StringComparer.Ordinal);

        var adminPassword = configuration["Seed:AdminPassword"] ?? "StackFive!Admin2026";
        var editorPassword = configuration["Seed:EditorPassword"] ?? "StackFive!Editor2026";

        var candidates = new[]
        {
            AdminUser.Create("admin@stack-five.dev", "Administrador Stack-Five", passwordHasher.Hash(adminPassword), UserRole.Admin),
            AdminUser.Create("editor@stack-five.dev", "Editor Stack-Five", passwordHasher.Hash(editorPassword), UserRole.Editor),
        };

        var missing = candidates
            .Where(u => !existing.Contains(u.Email.Value))
            .ToList();

        if (missing.Count == 0)
        {
            return;
        }

        await dbContext.AdminUsers.AddRangeAsync(missing, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        LogSeededUsers(logger, missing.Count);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "AdminUserSeeder insertó {Count} usuario(s) de desarrollo")]
    private static partial void LogSeededUsers(ILogger logger, int count);
}
