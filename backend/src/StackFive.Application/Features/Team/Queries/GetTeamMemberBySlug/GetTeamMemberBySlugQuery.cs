using MediatR;
using StackFive.Application.Features.Team.Dtos;

namespace StackFive.Application.Features.Team.Queries.GetTeamMemberBySlug;

public sealed record GetTeamMemberBySlugQuery(string Slug) : IRequest<TeamMemberDto>;
