using FluentValidation;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Commands.UpdatePost;

public sealed class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El identificador del artículo es obligatorio.");

        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El slug es obligatorio.")
            .Must(Slug.IsValid).WithMessage("El formato del slug no es válido.");

        RuleFor(x => x.Title)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El título es obligatorio.")
            .MaximumLength(BlogPost.MaxTitleLength);

        RuleFor(x => x.Excerpt)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El resumen es obligatorio.")
            .MaximumLength(BlogPost.MaxExcerptLength);

        RuleFor(x => x.Category)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("La categoría es obligatoria.")
            .MaximumLength(BlogPost.MaxCategoryLength);

        RuleFor(x => x.ReadTimeMinutes)
            .InclusiveBetween(1, 120).WithMessage("El tiempo de lectura debe estar entre 1 y 120 minutos.");

        RuleFor(x => x.Author)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El autor es obligatorio.")
            .Must(Slug.IsValid).WithMessage("El slug del autor no es válido.");

        RuleFor(x => x.Image)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("La imagen de portada es obligatoria.")
            .MaximumLength(BlogPost.MaxImageUrlLength);

        RuleFor(x => x.Body)
            .NotEmpty().WithMessage("El artículo debe contener al menos un bloque de contenido.");
    }
}
