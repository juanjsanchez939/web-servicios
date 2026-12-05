using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class Project : Entity
{
    public const int MaxTitleLength = 150;
    public const int MaxSummaryLength = 600;
    public const int MaxClientLength = 120;
    public const int MaxResultLength = 300;
    public const int MaxImageUrlLength = 300;

    public Slug Slug { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public string? Summary { get; private set; }
    public string? Client { get; private set; }
    public string? Result { get; private set; }
    public string? ImageUrl { get; private set; }
    public IReadOnlyList<string> Stack { get; private set; } = [];
    public int DisplayOrder { get; private set; }
    public bool IsPublished { get; private set; } = true;

    private Project()
    {
    }

    public static Project Create(
        string slug,
        string title,
        string? summary = null,
        string? client = null,
        string? result = null,
        string? imageUrl = null,
        IEnumerable<string>? stack = null,
        int displayOrder = 0,
        bool isPublished = true)
    {
        var slugVo = Slug.Create(slug);

        var trimmedTitle = title?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            throw new DomainException("El título del proyecto es obligatorio.");
        }

        if (trimmedTitle.Length > MaxTitleLength)
        {
            throw new DomainException($"El título no puede superar los {MaxTitleLength} caracteres.");
        }

        var cleanStack = stack?
            .Select(s => s?.Trim() ?? string.Empty)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray()
            ?? [];

        return new Project
        {
            Slug = slugVo,
            Title = trimmedTitle,
            Summary = NormalizeOptional(summary, MaxSummaryLength),
            Client = NormalizeOptional(client, MaxClientLength),
            Result = NormalizeOptional(result, MaxResultLength),
            ImageUrl = NormalizeOptional(imageUrl, MaxImageUrlLength),
            Stack = cleanStack,
            DisplayOrder = displayOrder,
            IsPublished = isPublished,
        };
    }

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"El texto no puede superar los {maxLength} caracteres.");
        }

        return trimmed;
    }
}
