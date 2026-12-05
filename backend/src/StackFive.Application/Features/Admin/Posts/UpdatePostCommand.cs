using FluentValidation;
using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Admin.Posts;

public sealed record UpdatePostCommand(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    string Category,
    DateOnly PublishedAt,
    int ReadTimeMinutes,
    string Author,
    string Image,
    bool IsFeatured,
    bool IsPublished,
    IReadOnlyList<PostBlockDto> Body) : IRequest<AdminPostDetailDto>;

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

public sealed class UpdatePostCommandHandler(
    IBlogRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePostCommand, AdminPostDetailDto>
{
    public async Task<AdminPostDetailDto> Handle(
        UpdatePostCommand request,
        CancellationToken cancellationToken)
    {
        var post = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Artículo no encontrado.");

        var slug = Slug.Create(request.Slug);
        if (await repository.ExistsBySlugAsync(slug, excludeId: post.Id, cancellationToken))
        {
            throw new ConflictException($"Ya existe otro artículo con el slug '{slug.Value}'.");
        }

        var blocks = request.Body
            .Select(b => PostBlock.Create(b.Type, b.Text, b.Items))
            .ToArray();

        post.Update(
            slug.Value,
            request.Title,
            request.Excerpt,
            request.Category,
            request.PublishedAt,
            request.ReadTimeMinutes,
            request.Author,
            request.Image,
            blocks,
            request.IsFeatured,
            request.IsPublished);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AdminPostMapper.ToDetail(post);
    }
}
