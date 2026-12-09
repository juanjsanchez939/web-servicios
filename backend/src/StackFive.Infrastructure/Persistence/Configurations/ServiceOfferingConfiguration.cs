using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class ServiceOfferingConfiguration : IEntityTypeConfiguration<ServiceOffering>
{
    public void Configure(EntityTypeBuilder<ServiceOffering> builder)
    {
        builder.ToTable("services");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(slug => slug.Value, value => Slug.Create(value))
            .IsRequired();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(ServiceOffering.MaxTitleLength)
            .IsRequired();

        builder.Property(x => x.ShortTitle)
            .HasColumnName("short_title")
            .HasMaxLength(ServiceOffering.MaxShortTitleLength)
            .IsRequired();

        builder.Property(x => x.Excerpt)
            .HasColumnName("excerpt")
            .HasMaxLength(ServiceOffering.MaxExcerptLength)
            .IsRequired();

        builder.Property(x => x.Icon)
            .HasColumnName("icon")
            .HasMaxLength(ServiceOffering.MaxIconLength)
            .IsRequired();

        builder.Property(x => x.ImageUrl)
            .HasColumnName("image_url")
            .HasMaxLength(ServiceOffering.MaxImageUrlLength)
            .IsRequired();

        builder.Property(x => x.IdealFor)
            .HasColumnName("ideal_for")
            .HasMaxLength(ServiceOffering.MaxIdealForLength)
            .IsRequired();

        builder.Property(x => x.Duration)
            .HasColumnName("duration")
            .HasMaxLength(ServiceOffering.MaxDurationLength)
            .IsRequired();

        builder.Property(x => x.Summary)
            .HasColumnName("summary")
            .HasMaxLength(ServiceOffering.MaxSummaryLength)
            .IsRequired();

        builder.Property(x => x.Features)
            .HasColumnName("features")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

        builder.Property(x => x.Deliverables)
            .HasColumnName("deliverables")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

        builder.Property(x => x.Stack)
            .HasColumnName("stack")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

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

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasDatabaseName("ux_services_slug");

        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder })
            .HasDatabaseName("ix_services_active_order");
    }
}
