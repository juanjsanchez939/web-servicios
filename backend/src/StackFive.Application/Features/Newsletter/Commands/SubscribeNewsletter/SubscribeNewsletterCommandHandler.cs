using MediatR;
using Microsoft.Extensions.Logging;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;

public sealed partial class SubscribeNewsletterCommandHandler(
    INewsletterRepository newsletterRepository,
    IUnitOfWork unitOfWork,
    ILogger<SubscribeNewsletterCommandHandler> logger)
    : IRequestHandler<SubscribeNewsletterCommand, SubscribeNewsletterResponse>
{
    public async Task<SubscribeNewsletterResponse> Handle(
        SubscribeNewsletterCommand request,
        CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        var existing = await newsletterRepository.GetByEmailAsync(email, cancellationToken);

        if (existing is not null)
        {
            if (existing.IsActive)
            {
                LogAlreadySubscribed(logger, existing.Id);
                return new SubscribeNewsletterResponse(
                    existing.Id,
                    Ok: true,
                    AlreadySubscribed: true,
                    existing.SubscribedAtUtc);
            }

            existing.Resubscribe();
            await unitOfWork.SaveChangesAsync(cancellationToken);
            LogResubscribed(logger, existing.Id);

            return new SubscribeNewsletterResponse(
                existing.Id,
                Ok: true,
                AlreadySubscribed: false,
                existing.SubscribedAtUtc);
        }

        var subscriber = NewsletterSubscriber.Create(email.Value);
        await newsletterRepository.AddAsync(subscriber, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogSubscribed(logger, subscriber.Id);

        return new SubscribeNewsletterResponse(
            subscriber.Id,
            Ok: true,
            AlreadySubscribed: false,
            subscriber.SubscribedAtUtc);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Nuevo suscriptor de newsletter {SubscriberId} registrado")]
    private static partial void LogSubscribed(ILogger logger, Guid subscriberId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Suscriptor de newsletter {SubscriberId} reactivado")]
    private static partial void LogResubscribed(ILogger logger, Guid subscriberId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Suscripción idempotente para suscriptor ya activo {SubscriberId}")]
    private static partial void LogAlreadySubscribed(ILogger logger, Guid subscriberId);
}
