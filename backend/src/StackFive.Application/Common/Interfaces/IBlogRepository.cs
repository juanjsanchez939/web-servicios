using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Common.Interfaces;

public interface IBlogRepository
{
    Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedAsync(
        string? category,
        bool? featured,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<BlogPost?> GetPublishedBySlugAsync(
        Slug slug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(
        BlogPost current,
        int limit,
        CancellationToken cancellationToken = default);
}
