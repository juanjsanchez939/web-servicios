using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using EmailValue = StackFive.Domain.ValueObjects.Email;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("contact_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(ContactMessage.MaxNameLength)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(EmailValue.MaxLength)
            .HasConversion(
                email => email.Value,
                value => EmailValue.Create(value))
            .IsRequired();

        builder.Property(x => x.Company)
            .HasColumnName("company")
            .HasMaxLength(ContactMessage.MaxCompanyLength);

        builder.Property(x => x.Service)
            .HasColumnName("service")
            .HasMaxLength(ServiceSlug.MaxLength)
            .HasConversion(
                service => service.Value,
                value => ServiceSlug.Create(value))
            .IsRequired();

        builder.Property(x => x.Message)
            .HasColumnName("message")
            .HasMaxLength(ContactMessage.MaxMessageLength)
            .IsRequired();

        builder.Property(x => x.Consent)
            .HasColumnName("consent")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(x => x.CreatedAtUtc)
            .HasDatabaseName("ix_contact_messages_created_at_utc");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("ix_contact_messages_status");
    }
}
