using System.Globalization;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Dtos;

public sealed record PostBlockDto(
    string Type,
    string? Text,
    IReadOnlyList<string>? Items);

public sealed record PostSummaryDto(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    string Category,
    string Date,
    string PublishedAt,
    string ReadTime,
    string Author,
    string Image,
    bool Featured);

public sealed record PostDetailDto(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    string Category,
    string Date,
    string PublishedAt,
    string ReadTime,
    string Author,
    string Image,
    bool Featured,
    IReadOnlyList<PostBlockDto> Body,
    IReadOnlyList<PostSummaryDto> Related);

public static class PostMapper
{
    private static readonly string[] SpanishShortMonths =
    [
        "ene", "feb", "mar", "abr", "may", "jun",
        "jul", "ago", "sep", "oct", "nov", "dic",
    ];

    public static PostSummaryDto ToSummaryDto(BlogPost post) =>
        new(
            Id: post.Id,
            Slug: post.Slug.Value,
            Title: post.Title,
            Excerpt: post.Excerpt,
            Category: post.Category,
            Date: FormatSpanishDate(post.PublishedAt),
            PublishedAt: post.PublishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ReadTime: $"{post.ReadTimeMinutes} min",
            Author: post.AuthorSlug.Value,
            Image: post.ImageUrl,
            Featured: post.IsFeatured);

    public static PostDetailDto ToDetailDto(BlogPost post, IReadOnlyList<BlogPost> related) =>
        new(
            Id: post.Id,
            Slug: post.Slug.Value,
            Title: post.Title,
            Excerpt: post.Excerpt,
            Category: post.Category,
            Date: FormatSpanishDate(post.PublishedAt),
            PublishedAt: post.PublishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ReadTime: $"{post.ReadTimeMinutes} min",
            Author: post.AuthorSlug.Value,
            Image: post.ImageUrl,
            Featured: post.IsFeatured,
            Body: post.Body.Select(ToBlockDto).ToArray(),
            Related: related.Select(ToSummaryDto).ToArray());

    private static PostBlockDto ToBlockDto(PostBlock block) =>
        new(block.Type, block.Text, block.Items);

    public static string FormatSpanishDate(DateOnly date) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{date.Day} {SpanishShortMonths[date.Month - 1]} {date.Year}");
}
