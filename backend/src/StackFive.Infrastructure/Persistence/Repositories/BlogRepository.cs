using Microsoft.EntityFrameworkCore;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class BlogRepository(AppDbContext dbContext) : IBlogRepository
{
    public async Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedAsync(
        string? category,
        bool? featured,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BlogPosts
            .AsNoTracking()
            .Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalized = category.Trim();
            query = query.Where(p => EF.Functions.ILike(p.Category, normalized));
        }

        if (featured.HasValue)
        {
            query = query.Where(p => p.IsFeatured == featured.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.PublishedAt)
            .ThenBy(p => p.Slug)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.BlogPosts
            .AsNoTracking()
            .Where(p => p.IsPublished)
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);

    public Task<BlogPost?> GetPublishedBySlugAsync(
        Slug slug,
        CancellationToken cancellationToken = default) =>
        dbContext.BlogPosts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IsPublished && p.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(
        BlogPost current,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var sameCategory = await dbContext.BlogPosts
            .AsNoTracking()
            .Where(p => p.IsPublished && p.Id != current.Id && p.Category == current.Category)
            .OrderByDescending(p => p.PublishedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (sameCategory.Count >= limit)
        {
            return sameCategory;
        }

        var remaining = limit - sameCategory.Count;
        var excludedIds = sameCategory.Select(p => p.Id).Append(current.Id).ToArray();

        var others = await dbContext.BlogPosts
            .AsNoTracking()
            .Where(p => p.IsPublished && !excludedIds.Contains(p.Id))
            .OrderByDescending(p => p.PublishedAt)
            .Take(remaining)
            .ToListAsync(cancellationToken);

        return [.. sameCategory, .. others];
    }

    public async Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.BlogPosts.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(p => p.PublishedAt)
            .ThenByDescending(p => p.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.BlogPosts.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> ExistsBySlugAsync(
        Slug slug,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.BlogPosts
            .AsNoTracking()
            .AnyAsync(
                p => p.Slug == slug && (!excludeId.HasValue || p.Id != excludeId.Value),
                cancellationToken);

    public async Task AddAsync(BlogPost post, CancellationToken cancellationToken = default)
    {
        await dbContext.BlogPosts.AddAsync(post, cancellationToken);
    }

    public void Remove(BlogPost post)
    {
        dbContext.BlogPosts.Remove(post);
    }
}
