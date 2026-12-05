using FluentValidation;
using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Team.Dtos;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Team.GetTeamMemberBySlug;

public sealed record GetTeamMemberBySlugQuery(string Slug) : IRequest<TeamMemberDto>;

public sealed class GetTeamMemberBySlugQueryValidator : AbstractValidator<GetTeamMemberBySlugQuery>
{
    public GetTeamMemberBySlugQueryValidator()
    {
        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El slug del perfil es obligatorio.")
            .Must(Slug.IsValid)
            .WithMessage("El formato del slug no es válido.");
    }
}

public sealed class GetTeamMemberBySlugQueryHandler(ITeamRepository repository)
    : IRequestHandler<GetTeamMemberBySlugQuery, TeamMemberDto>
{
    public async Task<TeamMemberDto> Handle(
        GetTeamMemberBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var slug = Slug.Create(request.Slug);
        var member = await repository.GetActiveBySlugAsync(slug, cancellationToken)
            ?? throw new NotFoundException("Perfil no encontrado.");

        return TeamMapper.ToDto(member);
    }
}
