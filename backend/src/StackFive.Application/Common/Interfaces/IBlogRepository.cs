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

    Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        Slug slug,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(BlogPost post, CancellationToken cancellationToken = default);

    void Remove(BlogPost post);
}
