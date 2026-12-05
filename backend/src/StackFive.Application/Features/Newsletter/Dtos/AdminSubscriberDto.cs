using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Newsletter.Dtos;

public sealed record AdminSubscriberDto(
    Guid Id,
    string Email,
    bool IsActive,
    DateTime SubscribedAtUtc,
    DateTime? UnsubscribedAtUtc)
{
    public static AdminSubscriberDto FromEntity(NewsletterSubscriber entity) =>
        new(
            entity.Id,
            entity.Email.Value,
            entity.IsActive,
            entity.SubscribedAtUtc,
            entity.UnsubscribedAtUtc);
}
