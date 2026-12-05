using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackFive.Application.Common.Interfaces;

namespace StackFive.Infrastructure.Email;

public sealed partial class SmtpEmailService(
    IOptions<EmailOptions> options,
    ILogger<SmtpEmailService> logger) : IEmailService
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendContactNotificationAsync(
        ContactNotificationEmail notification,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            LogEmailDisabled(logger, notification.ContactId);
            return;
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName, Encoding.UTF8),
            Subject = $"[Stack-Five] Nueva consulta ({notification.Service}) de {notification.Name}",
            SubjectEncoding = Encoding.UTF8,
            Body = BuildBody(notification),
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = false,
        };

        mail.To.Add(_options.NotificationRecipient);
        mail.ReplyToList.Add(new MailAddress(notification.Email, notification.Name));

        using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
        {
            EnableSsl = _options.UseSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Timeout = 10_000,
        };

        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            client.Credentials = new NetworkCredential(_options.Username, _options.Password);
        }

        await client.SendMailAsync(mail, cancellationToken);
        LogNotificationSent(logger, notification.ContactId, _options.NotificationRecipient);
    }

    private static string BuildBody(ContactNotificationEmail n)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Nueva consulta recibida desde stack-five.dev");
        sb.AppendLine("--------------------------------------------------");
        sb.AppendLine(CultureInfo.InvariantCulture, $"ID:       {n.ContactId}");
        sb.AppendLine(CultureInfo.InvariantCulture, $"Fecha:    {n.CreatedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
        sb.AppendLine(CultureInfo.InvariantCulture, $"Nombre:   {n.Name}");
        sb.AppendLine(CultureInfo.InvariantCulture, $"Email:    {n.Email}");
        if (!string.IsNullOrWhiteSpace(n.Company))
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"Empresa:  {n.Company}");
        }
        sb.AppendLine(CultureInfo.InvariantCulture, $"Servicio: {n.Service}");
        sb.AppendLine("--------------------------------------------------");
        sb.AppendLine("Mensaje:");
        sb.AppendLine(n.Message);
        return sb.ToString();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Envío de email deshabilitado; se omite notificación para consulta {ContactId}")]
    private static partial void LogEmailDisabled(ILogger logger, Guid contactId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Notificación de consulta {ContactId} enviada a {Recipient}")]
    private static partial void LogNotificationSent(ILogger logger, Guid contactId, string recipient);
}
