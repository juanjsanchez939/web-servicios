using FluentValidation;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Services.Queries.GetServiceBySlug;

public sealed class GetServiceBySlugQueryValidator : AbstractValidator<GetServiceBySlugQuery>
{
    public GetServiceBySlugQueryValidator()
    {
        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El slug del servicio es obligatorio.")
            .Must(Slug.IsValid)
            .WithMessage("El formato del slug no es válido.");
    }
}
