using FluentValidation;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Queries.GetPostBySlug;

public sealed class GetPostBySlugQueryValidator : AbstractValidator<GetPostBySlugQuery>
{
    public GetPostBySlugQueryValidator()
    {
        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El slug del artículo es obligatorio.")
            .Must(Slug.IsValid)
            .WithMessage("El formato del slug no es válido.");

        RuleFor(x => x.RelatedLimit)
            .InclusiveBetween(0, 10)
            .WithMessage("El límite de relacionados debe estar entre 0 y 10.");
    }
}
