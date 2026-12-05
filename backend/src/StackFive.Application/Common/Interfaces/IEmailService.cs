namespace StackFive.Application.Common.Interfaces;

public sealed record ContactNotificationEmail(
    Guid ContactId,
    string Name,
    string Email,
    string? Company,
    string Service,
    string Message,
    DateTime CreatedAtUtc);

public interface IEmailService
{
    Task SendContactNotificationAsync(
        ContactNotificationEmail notification,
        CancellationToken cancellationToken = default);
}
