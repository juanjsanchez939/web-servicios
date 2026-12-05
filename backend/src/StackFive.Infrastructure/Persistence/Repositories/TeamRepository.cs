using Microsoft.EntityFrameworkCore;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class TeamRepository(AppDbContext dbContext) : ITeamRepository
{
    public async Task<IReadOnlyList<TeamMember>> GetActiveMembersAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.TeamMembers
            .AsNoTracking()
            .Where(m => m.IsActive)
            .OrderBy(m => m.DisplayOrder)
            .ThenBy(m => m.Slug)
            .ToListAsync(cancellationToken);

    public Task<TeamMember?> GetActiveBySlugAsync(
        Slug slug,
        CancellationToken cancellationToken = default) =>
        dbContext.TeamMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.IsActive && m.Slug == slug, cancellationToken);
}
