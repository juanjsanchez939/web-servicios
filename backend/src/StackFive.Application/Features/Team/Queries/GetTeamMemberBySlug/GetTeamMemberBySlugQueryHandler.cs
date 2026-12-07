using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Team.Dtos;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Team.Queries.GetTeamMemberBySlug;

public sealed class GetTeamMemberBySlugQueryHandler(ITeamRepository repository)
    : IRequestHandler<GetTeamMemberBySlugQuery, TeamMemberDto>
{
    public async Task<TeamMemberDto> Handle(
        GetTeamMemberBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var slug = Slug.Create(request.Slug);
        var canonicalSlug = slug.Value switch
        {
            "angela-publiese" => Slug.Create("angela-pugliese"),
            "rodrigo-alamino" => Slug.Create("rodrigo-canadas"),
            _ => slug,
        };
        var member = await repository.GetActiveBySlugAsync(canonicalSlug, cancellationToken)
            ?? throw new NotFoundException("Perfil no encontrado.");

        return TeamMapper.ToDto(member);
    }
}
