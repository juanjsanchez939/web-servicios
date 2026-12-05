using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Team.Dtos;

namespace StackFive.Application.Features.Team.GetTeam;

public sealed record GetTeamQuery : IRequest<IReadOnlyList<TeamMemberDto>>;

public sealed class GetTeamQueryHandler(ITeamRepository repository)
    : IRequestHandler<GetTeamQuery, IReadOnlyList<TeamMemberDto>>
{
    public async Task<IReadOnlyList<TeamMemberDto>> Handle(
        GetTeamQuery request,
        CancellationToken cancellationToken)
    {
        var members = await repository.GetActiveMembersAsync(cancellationToken);
        return members.Select(TeamMapper.ToDto).ToArray();
    }
}
