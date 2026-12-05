using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");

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
            .HasMaxLength(Project.MaxTitleLength)
            .IsRequired();

        builder.Property(x => x.Summary)
            .HasColumnName("summary")
            .HasMaxLength(Project.MaxSummaryLength);

        builder.Property(x => x.Client)
            .HasColumnName("client")
            .HasMaxLength(Project.MaxClientLength);

        builder.Property(x => x.Result)
            .HasColumnName("result")
            .HasMaxLength(Project.MaxResultLength);

        builder.Property(x => x.ImageUrl)
            .HasColumnName("image_url")
            .HasMaxLength(Project.MaxImageUrlLength);

        builder.Property(x => x.Stack)
            .HasColumnName("stack")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasDatabaseName("ux_projects_slug");

        builder.HasIndex(x => new { x.IsPublished, x.DisplayOrder })
            .HasDatabaseName("ix_projects_published_order");
    }
}
