using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using EmailValue = StackFive.Domain.ValueObjects.Email;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class NewsletterSubscriberConfiguration : IEntityTypeConfiguration<NewsletterSubscriber>
{
    public void Configure(EntityTypeBuilder<NewsletterSubscriber> builder)
    {
        builder.ToTable("newsletter_subscribers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(EmailValue.MaxLength)
            .HasConversion(
                email => email.Value,
                value => EmailValue.Create(value))
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.SubscribedAtUtc)
            .HasColumnName("subscribed_at_utc")
            .IsRequired();

        builder.Property(x => x.UnsubscribedAtUtc)
            .HasColumnName("unsubscribed_at_utc");

        builder.Property(x => x.UnsubscribeToken)
            .HasColumnName("unsubscribe_token")
            .HasMaxLength(NewsletterSubscriber.UnsubscribeTokenLength)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("ux_newsletter_subscribers_email");

        builder.HasIndex(x => x.UnsubscribeToken)
            .IsUnique()
            .HasDatabaseName("ux_newsletter_subscribers_unsubscribe_token");
    }
}
