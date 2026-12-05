using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Team.Dtos;

public sealed record TeamMemberDto(
    Guid Id,
    string Slug,
    string Name,
    string Role,
    string ShortRole,
    string Image,
    string Bio,
    IReadOnlyList<string> Skills,
    IReadOnlyList<string> Tools,
    IReadOnlyList<string> Contributions);

public static class TeamMapper
{
    public static TeamMemberDto ToDto(TeamMember member) =>
        new(
            Id: member.Id,
            Slug: member.Slug.Value,
            Name: member.Name,
            Role: member.Role,
            ShortRole: member.ShortRole,
            Image: member.ImageUrl,
            Bio: member.Bio,
            Skills: member.Skills,
            Tools: member.Tools,
            Contributions: member.Contributions);
}
