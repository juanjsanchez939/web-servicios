using MediatR;
using Microsoft.Extensions.Logging;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Contact.SubmitContact;

public sealed partial class SubmitContactCommandHandler(
    IContactRepository contactRepository,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    ILogger<SubmitContactCommandHandler> logger)
    : IRequestHandler<SubmitContactCommand, SubmitContactResponse>
{
    public async Task<SubmitContactResponse> Handle(
        SubmitContactCommand request,
        CancellationToken cancellationToken)
    {
        var contact = ContactMessage.Create(
            request.Name,
            request.Email,
            request.Company,
            request.Service,
            request.Message,
            request.Consent);

        await contactRepository.AddAsync(contact, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        LogContactPersisted(logger, contact.Id, contact.Service.Value);

        await TrySendNotificationAsync(contact, cancellationToken);

        return new SubmitContactResponse(contact.Id, Ok: true, contact.CreatedAtUtc);
    }

    private async Task TrySendNotificationAsync(ContactMessage contact, CancellationToken cancellationToken)
    {
        var notification = new ContactNotificationEmail(
            contact.Id,
            contact.Name,
            contact.Email.Value,
            contact.Company,
            contact.Service.Value,
            contact.Message,
            contact.CreatedAtUtc);

        try
        {
            await emailService.SendContactNotificationAsync(notification, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // El lead ya quedó persistido en DB: registramos el fallo de notificación sin perder la consulta.
            LogEmailNotificationFailed(logger, ex, contact.Id);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Consulta de contacto {ContactId} persistida para servicio {Service}")]
    private static partial void LogContactPersisted(ILogger logger, Guid contactId, string service);

    [LoggerMessage(Level = LogLevel.Error, Message = "No se pudo enviar la notificación por email para la consulta {ContactId}")]
    private static partial void LogEmailNotificationFailed(ILogger logger, Exception exception, Guid contactId);
}
