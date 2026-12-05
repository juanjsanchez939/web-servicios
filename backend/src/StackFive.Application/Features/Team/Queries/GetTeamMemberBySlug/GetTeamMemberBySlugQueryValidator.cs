using FluentValidation;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Team.Queries.GetTeamMemberBySlug;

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
