using MediatR;
using StackFive.Application.Features.Team.Dtos;

namespace StackFive.Application.Features.Team.Queries.GetTeam;

public sealed record GetTeamQuery : IRequest<IReadOnlyList<TeamMemberDto>>;
