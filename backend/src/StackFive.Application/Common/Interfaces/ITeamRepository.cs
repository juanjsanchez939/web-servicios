using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Common.Interfaces;

public interface ITeamRepository
{
    Task<IReadOnlyList<TeamMember>> GetActiveMembersAsync(CancellationToken cancellationToken = default);
    Task<TeamMember?> GetActiveBySlugAsync(Slug slug, CancellationToken cancellationToken = default);
}
