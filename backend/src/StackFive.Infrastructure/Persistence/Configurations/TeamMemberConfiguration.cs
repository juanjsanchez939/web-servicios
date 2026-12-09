using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Configurations;

public sealed class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("team_members");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(Slug.MaxLength)
            .HasConversion(slug => slug.Value, value => Slug.Create(value))
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(TeamMember.MaxNameLength)
            .IsRequired();

        builder.Property(x => x.Role)
            .HasColumnName("role")
            .HasMaxLength(TeamMember.MaxRoleLength)
            .IsRequired();

        builder.Property(x => x.ShortRole)
            .HasColumnName("short_role")
            .HasMaxLength(TeamMember.MaxShortRoleLength)
            .IsRequired();

        builder.Property(x => x.ImageUrl)
            .HasColumnName("image_url")
            .HasMaxLength(TeamMember.MaxImageUrlLength)
            .IsRequired();

        builder.Property(x => x.Bio)
            .HasColumnName("bio")
            .HasMaxLength(TeamMember.MaxBioLength)
            .IsRequired();

        builder.Property(x => x.Skills)
            .HasColumnName("skills")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

        builder.Property(x => x.Tools)
            .HasColumnName("tools")
            .HasColumnType("jsonb")
            .HasConversion(StringListJsonMapping.Converter)
            .Metadata.SetValueComparer(StringListJsonMapping.Comparer);

        builder.Property(x => x.Contributions)
            .HasColumnName("contributions")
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
            .HasDatabaseName("ux_team_members_slug");

        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder })
            .HasDatabaseName("ix_team_members_active_order");
    }
}
