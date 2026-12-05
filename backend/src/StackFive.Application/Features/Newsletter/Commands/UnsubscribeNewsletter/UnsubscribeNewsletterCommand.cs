using MediatR;

namespace StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;

public sealed record UnsubscribeNewsletterCommand(string Token) : IRequest<UnsubscribeNewsletterResponse>;

public sealed record UnsubscribeNewsletterResponse(bool Ok);
