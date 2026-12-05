using MediatR;
using Microsoft.Extensions.Logging;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;

namespace StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;

public sealed partial class UnsubscribeNewsletterCommandHandler(
    INewsletterRepository newsletterRepository,
    IUnitOfWork unitOfWork,
    ILogger<UnsubscribeNewsletterCommandHandler> logger)
    : IRequestHandler<UnsubscribeNewsletterCommand, UnsubscribeNewsletterResponse>
{
    public async Task<UnsubscribeNewsletterResponse> Handle(
        UnsubscribeNewsletterCommand request,
        CancellationToken cancellationToken)
    {
        var token = request.Token.Trim();
        var subscriber = await newsletterRepository.GetByUnsubscribeTokenAsync(token, cancellationToken);

        if (subscriber is null)
        {
            throw new NotFoundException("No encontramos una suscripción asociada a ese enlace.");
        }

        subscriber.Unsubscribe();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogUnsubscribed(logger, subscriber.Id);

        return new UnsubscribeNewsletterResponse(Ok: true);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Suscriptor de newsletter {SubscriberId} dado de baja")]
    private static partial void LogUnsubscribed(ILogger logger, Guid subscriberId);
}
