using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class ServiceFaqConfiguration : IEntityTypeConfiguration<ServiceFaq>
{
    public void Configure(EntityTypeBuilder<ServiceFaq> builder)
    {
        builder.ToTable("service_faqs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(code => code.Value, value => Slug.Create(value))
            .IsRequired();

        builder.Property(x => x.Question)
            .HasColumnName("question")
            .HasMaxLength(ServiceFaq.MaxQuestionLength)
            .IsRequired();

        builder.Property(x => x.Answer)
            .HasColumnName("answer")
            .HasMaxLength(ServiceFaq.MaxAnswerLength)
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("ux_service_faqs_code");

        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder })
            .HasDatabaseName("ix_service_faqs_active_order");
    }
}
