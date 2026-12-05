using MediatR;

namespace StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;

public sealed record SubscribeNewsletterCommand(string Email) : IRequest<SubscribeNewsletterResponse>;

public sealed record SubscribeNewsletterResponse(
    Guid Id,
    bool Ok,
    bool AlreadySubscribed,
    DateTime SubscribedAtUtc);
