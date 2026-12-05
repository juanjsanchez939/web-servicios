using StackFive.Domain.Entities;
using StackFive.Domain.Exceptions;
using Xunit;

namespace StackFive.Domain.Tests.Newsletter;

public sealed class NewsletterSubscriberTests
{
    [Fact]
    public void Create_NormalizesEmailAndInitializesActiveSubscriberWithToken()
    {
        var subscriber = NewsletterSubscriber.Create("  Dev@Stack-Five.DEV  ");

        Assert.Equal("dev@stack-five.dev", subscriber.Email.Value);
        Assert.True(subscriber.IsActive);
        Assert.Null(subscriber.UnsubscribedAtUtc);
        Assert.Equal(NewsletterSubscriber.UnsubscribeTokenLength, subscriber.UnsubscribeToken.Length);
    }

    [Fact]
    public void Create_WhenInvalidEmail_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => NewsletterSubscriber.Create("correo-invalido"));
    }

    [Fact]
    public void UnsubscribeAndResubscribe_UpdateStateAndRotateToken()
    {
        var subscriber = NewsletterSubscriber.Create("dev@stack-five.dev");
        var originalToken = subscriber.UnsubscribeToken;

        subscriber.Unsubscribe();

        Assert.False(subscriber.IsActive);
        Assert.NotNull(subscriber.UnsubscribedAtUtc);
        Assert.NotNull(subscriber.UpdatedAtUtc);

        subscriber.Resubscribe();

        Assert.True(subscriber.IsActive);
        Assert.Null(subscriber.UnsubscribedAtUtc);
        Assert.NotEqual(originalToken, subscriber.UnsubscribeToken);
    }
}
