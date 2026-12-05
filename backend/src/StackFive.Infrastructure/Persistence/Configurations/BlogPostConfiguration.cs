using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private sealed record SerializedBlock(string Type, string? Text, string[]? Items);

    public void Configure(EntityTypeBuilder<BlogPost> builder)
    {
        builder.ToTable("blog_posts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(
                slug => slug.Value,
                value => Slug.Create(value))
            .IsRequired();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(BlogPost.MaxTitleLength)
            .IsRequired();

        builder.Property(x => x.Excerpt)
            .HasColumnName("excerpt")
            .HasMaxLength(BlogPost.MaxExcerptLength)
            .IsRequired();

        builder.Property(x => x.Category)
            .HasColumnName("category")
            .HasMaxLength(BlogPost.MaxCategoryLength)
            .IsRequired();

        builder.Property(x => x.PublishedAt)
            .HasColumnName("published_at")
            .IsRequired();

        builder.Property(x => x.ReadTimeMinutes)
            .HasColumnName("read_time_minutes")
            .IsRequired();

        builder.Property(x => x.AuthorSlug)
            .HasColumnName("author_slug")
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(
                slug => slug.Value,
                value => Slug.Create(value))
            .IsRequired();

        builder.Property(x => x.ImageUrl)
            .HasColumnName("image_url")
            .HasMaxLength(BlogPost.MaxImageUrlLength)
            .IsRequired();

        builder.Property(x => x.IsFeatured)
            .HasColumnName("is_featured")
            .IsRequired();

        builder.Property(x => x.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        var bodyComparer = new ValueComparer<IReadOnlyList<PostBlock>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            c => c.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            c => c.ToArray());

        builder.Property(x => x.Body)
            .HasColumnName("body")
            .HasColumnType("jsonb")
            .HasConversion(
                blocks => SerializeBlocks(blocks),
                json => DeserializeBlocks(json))
            .Metadata.SetValueComparer(bodyComparer);

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasDatabaseName("ux_blog_posts_slug");

        builder.HasIndex(x => new { x.IsPublished, x.PublishedAt })
            .HasDatabaseName("ix_blog_posts_published_date");

        builder.HasIndex(x => x.Category)
            .HasDatabaseName("ix_blog_posts_category");
    }

    private static string SerializeBlocks(IReadOnlyList<PostBlock> blocks)
    {
        var dto = blocks.Select(b => new SerializedBlock(b.Type, b.Text, b.Items?.ToArray())).ToArray();
        return JsonSerializer.Serialize(dto, JsonOptions);
    }

    private static PostBlock[] DeserializeBlocks(string json)
    {
        var raw = JsonSerializer.Deserialize<SerializedBlock[]>(json, JsonOptions) ?? [];
        return raw.Select(b => PostBlock.Create(b.Type, b.Text, b.Items)).ToArray();
    }
}
