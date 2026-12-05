using StackFive.Domain.Entities;
using StackFive.Domain.Enums;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Domain.Tests.Auth;

public sealed class AdminUserTests
{
    [Fact]
    public void Create_NormalizesEmailAndTracksLoginAndDeactivation()
    {
        var user = AdminUser.Create("  Admin@Stack-Five.DEV ", " Admin ", "v1.100000.salt.hash", UserRole.Admin);

        Assert.Equal("admin@stack-five.dev", user.Email.Value);
        Assert.Equal("Admin", user.Name);
        Assert.Equal(UserRole.Admin, user.Role);
        Assert.True(user.IsActive);
        Assert.Null(user.LastLoginAtUtc);

        user.RecordLogin();
        Assert.NotNull(user.LastLoginAtUtc);
        Assert.NotNull(user.UpdatedAtUtc);

        user.Deactivate();
        Assert.False(user.IsActive);
    }

    [Fact]
    public void Create_WhenInvalidInput_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => AdminUser.Create("mal", "Admin", "hash", UserRole.Admin));
        Assert.Throws<DomainException>(() => AdminUser.Create("a@b.dev", " ", "hash", UserRole.Admin));
        Assert.Throws<DomainException>(() => AdminUser.Create("a@b.dev", "Admin", " ", UserRole.Admin));
    }

    [Fact]
    public void BlogPost_Update_MutatesContentAndSetsUpdatedTimestamp()
    {
        var post = BlogPost.Create(
            "borrador-inicial",
            "Borrador",
            "Resumen",
            ".NET",
            new DateOnly(2026, 12, 1),
            4,
            "rodrigo-rivera",
            "/images/backend.png",
            [PostBlock.Paragraph("Texto inicial.")],
            isFeatured: false,
            isPublished: false);

        post.Update(
            "articulo-publicado",
            "Artículo Publicado",
            "Resumen final",
            ".NET",
            new DateOnly(2026, 12, 5),
            6,
            "rodrigo-rivera",
            "/images/backend.png",
            [PostBlock.Paragraph("Texto final.")],
            isFeatured: true,
            isPublished: true);

        Assert.Equal("articulo-publicado", post.Slug.Value);
        Assert.True(post.IsPublished);
        Assert.True(post.IsFeatured);
        Assert.NotNull(post.UpdatedAtUtc);
    }
}
