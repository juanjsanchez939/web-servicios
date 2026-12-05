using Microsoft.EntityFrameworkCore;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using EmailValue = StackFive.Domain.ValueObjects.Email;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class NewsletterRepository(AppDbContext dbContext) : INewsletterRepository
{
    public Task<NewsletterSubscriber?> GetByEmailAsync(
        EmailValue email,
        CancellationToken cancellationToken = default) =>
        dbContext.NewsletterSubscribers
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(
        string token,
        CancellationToken cancellationToken = default) =>
        dbContext.NewsletterSubscribers
            .FirstOrDefaultAsync(x => x.UnsubscribeToken == token, cancellationToken);

    public async Task AddAsync(
        NewsletterSubscriber subscriber,
        CancellationToken cancellationToken = default)
    {
        await dbContext.NewsletterSubscribers.AddAsync(subscriber, cancellationToken);
    }

    public async Task<(IReadOnlyList<NewsletterSubscriber> Items, int TotalCount)> GetPagedAsync(
        bool? activeOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.NewsletterSubscribers.AsNoTracking();

        if (activeOnly.HasValue)
        {
            query = query.Where(x => x.IsActive == activeOnly.Value);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.SubscribedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
