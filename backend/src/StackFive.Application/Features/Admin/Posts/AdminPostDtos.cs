using System.Globalization;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Admin.Posts;

public sealed record AdminPostSummaryDto(
    Guid Id,
    string Slug,
    string Title,
    string Category,
    string PublishedAt,
    int ReadTimeMinutes,
    string Author,
    bool IsFeatured,
    bool IsPublished,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record AdminPostDetailDto(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    string Category,
    string PublishedAt,
    int ReadTimeMinutes,
    string Author,
    string Image,
    bool IsFeatured,
    bool IsPublished,
    IReadOnlyList<PostBlockDto> Body,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public static class AdminPostMapper
{
    public static AdminPostSummaryDto ToSummary(BlogPost post) =>
        new(
            post.Id,
            post.Slug.Value,
            post.Title,
            post.Category,
            post.PublishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            post.ReadTimeMinutes,
            post.AuthorSlug.Value,
            post.IsFeatured,
            post.IsPublished,
            post.CreatedAtUtc,
            post.UpdatedAtUtc);

    public static AdminPostDetailDto ToDetail(BlogPost post) =>
        new(
            post.Id,
            post.Slug.Value,
            post.Title,
            post.Excerpt,
            post.Category,
            post.PublishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            post.ReadTimeMinutes,
            post.AuthorSlug.Value,
            post.ImageUrl,
            post.IsFeatured,
            post.IsPublished,
            post.Body.Select(b => new PostBlockDto(b.Type, b.Text, b.Items)).ToArray(),
            post.CreatedAtUtc,
            post.UpdatedAtUtc);
}
