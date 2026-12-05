using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Common.Interfaces;

public interface INewsletterRepository
{
    Task<NewsletterSubscriber?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
    Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(string token, CancellationToken cancellationToken = default);
    Task AddAsync(NewsletterSubscriber subscriber, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<NewsletterSubscriber> Items, int TotalCount)> GetPagedAsync(
        bool? activeOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
