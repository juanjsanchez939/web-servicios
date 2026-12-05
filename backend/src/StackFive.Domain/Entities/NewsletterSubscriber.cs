using StackFive.Domain.Common;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class NewsletterSubscriber : Entity
{
    public const int UnsubscribeTokenLength = 32;

    public Email Email { get; private set; } = null!;
    public bool IsActive { get; private set; } = true;
    public DateTime SubscribedAtUtc { get; private set; }
    public DateTime? UnsubscribedAtUtc { get; private set; }
    public string UnsubscribeToken { get; private set; } = string.Empty;

    private NewsletterSubscriber()
    {
    }

    public static NewsletterSubscriber Create(string email)
    {
        var emailVo = Email.Create(email);
        var now = DateTime.UtcNow;

        return new NewsletterSubscriber
        {
            Email = emailVo,
            IsActive = true,
            SubscribedAtUtc = now,
            UnsubscribedAtUtc = null,
            UnsubscribeToken = GenerateToken(),
        };
    }

    public void Unsubscribe()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        UnsubscribedAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void Resubscribe()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
        SubscribedAtUtc = DateTime.UtcNow;
        UnsubscribedAtUtc = null;
        UnsubscribeToken = GenerateToken();
        Touch();
    }

    private static string GenerateToken() => Guid.NewGuid().ToString("N");
}
