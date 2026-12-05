using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class BlogPost : Entity
{
    public const int MaxTitleLength = 200;
    public const int MaxExcerptLength = 500;
    public const int MaxCategoryLength = 60;
    public const int MaxImageUrlLength = 300;

    public Slug Slug { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public string Excerpt { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public DateOnly PublishedAt { get; private set; }
    public int ReadTimeMinutes { get; private set; }
    public Slug AuthorSlug { get; private set; } = null!;
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsFeatured { get; private set; }
    public bool IsPublished { get; private set; }
    public IReadOnlyList<PostBlock> Body { get; private set; } = [];

    private BlogPost()
    {
    }

    public static BlogPost Create(
        string slug,
        string title,
        string excerpt,
        string category,
        DateOnly publishedAt,
        int readTimeMinutes,
        string authorSlug,
        string imageUrl,
        IEnumerable<PostBlock> body,
        bool isFeatured = false,
        bool isPublished = true)
    {
        var slugVo = Slug.Create(slug);
        var authorVo = Slug.Create(authorSlug);

        var trimmedTitle = ValidateRequiredText(title, MaxTitleLength, "El título es obligatorio.");
        var trimmedExcerpt = ValidateRequiredText(excerpt, MaxExcerptLength, "El resumen es obligatorio.");
        var trimmedCategory = ValidateRequiredText(category, MaxCategoryLength, "La categoría es obligatoria.");
        var trimmedImage = ValidateRequiredText(imageUrl, MaxImageUrlLength, "La imagen de portada es obligatoria.");

        if (readTimeMinutes < 1 || readTimeMinutes > 120)
        {
            throw new DomainException("El tiempo de lectura debe estar entre 1 y 120 minutos.");
        }

        var blocks = body?.ToList() ?? [];
        if (blocks.Count == 0)
        {
            throw new DomainException("El artículo debe contener al menos un bloque de contenido.");
        }

        return new BlogPost
        {
            Slug = slugVo,
            Title = trimmedTitle,
            Excerpt = trimmedExcerpt,
            Category = trimmedCategory,
            PublishedAt = publishedAt,
            ReadTimeMinutes = readTimeMinutes,
            AuthorSlug = authorVo,
            ImageUrl = trimmedImage,
            IsFeatured = isFeatured,
            IsPublished = isPublished,
            Body = blocks,
        };
    }

    public void Publish()
    {
        if (IsPublished)
        {
            return;
        }

        IsPublished = true;
        Touch();
    }

    public void Unpublish()
    {
        if (!IsPublished)
        {
            return;
        }

        IsPublished = false;
        Touch();
    }

    public void SetFeatured(bool featured)
    {
        if (IsFeatured == featured)
        {
            return;
        }

        IsFeatured = featured;
        Touch();
    }

    public void Update(
        string slug,
        string title,
        string excerpt,
        string category,
        DateOnly publishedAt,
        int readTimeMinutes,
        string authorSlug,
        string imageUrl,
        IEnumerable<PostBlock> body,
        bool isFeatured,
        bool isPublished)
    {
        var slugVo = Slug.Create(slug);
        var authorVo = Slug.Create(authorSlug);
        var trimmedTitle = ValidateRequiredText(title, MaxTitleLength, "El título es obligatorio.");
        var trimmedExcerpt = ValidateRequiredText(excerpt, MaxExcerptLength, "El resumen es obligatorio.");
        var trimmedCategory = ValidateRequiredText(category, MaxCategoryLength, "La categoría es obligatoria.");
        var trimmedImage = ValidateRequiredText(imageUrl, MaxImageUrlLength, "La imagen de portada es obligatoria.");

        if (readTimeMinutes < 1 || readTimeMinutes > 120)
        {
            throw new DomainException("El tiempo de lectura debe estar entre 1 y 120 minutos.");
        }

        var blocks = body?.ToList() ?? [];
        if (blocks.Count == 0)
        {
            throw new DomainException("El artículo debe contener al menos un bloque de contenido.");
        }

        Slug = slugVo;
        Title = trimmedTitle;
        Excerpt = trimmedExcerpt;
        Category = trimmedCategory;
        PublishedAt = publishedAt;
        ReadTimeMinutes = readTimeMinutes;
        AuthorSlug = authorVo;
        ImageUrl = trimmedImage;
        Body = blocks;
        IsFeatured = isFeatured;
        IsPublished = isPublished;
        Touch();
    }

    private static string ValidateRequiredText(string value, int maxLength, string requiredMessage)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new DomainException(requiredMessage);
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"El texto no puede superar los {maxLength} caracteres.");
        }

        return trimmed;
    }
}
