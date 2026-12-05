using StackFive.Domain.Entities;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Domain.Tests.Blog;

public sealed class BlogPostTests
{
    [Theory]
    [InlineData("react-que-va-a-crecer", "react-que-va-a-crecer")]
    [InlineData("  APIs-DotNet-10  ", "apis-dotnet-10")]
    public void Slug_Create_NormalizesValidKebabCase(string raw, string expected)
    {
        var slug = Slug.Create(raw);

        Assert.Equal(expected, slug.Value);
        Assert.True(Slug.IsValid(raw));
    }

    [Theory]
    [InlineData("")]
    [InlineData("con espacios")]
    [InlineData("con_guion_bajo")]
    [InlineData("-guion-inicial")]
    [InlineData("doble--guion")]
    public void Slug_Create_WhenInvalid_ThrowsDomainException(string raw)
    {
        Assert.Throws<DomainException>(() => Slug.Create(raw));
        Assert.False(Slug.IsValid(raw));
    }

    [Fact]
    public void PostBlock_ValidatesTypeAndPayload()
    {
        var paragraph = PostBlock.Paragraph("  Texto de prueba  ");
        var list = PostBlock.List("Uno", "  Dos  ");

        Assert.Equal("p", paragraph.Type);
        Assert.Equal("Texto de prueba", paragraph.Text);
        Assert.Null(paragraph.Items);

        Assert.Equal("ul", list.Type);
        Assert.Null(list.Text);
        Assert.Equal(["Uno", "Dos"], list.Items);

        Assert.Throws<DomainException>(() => PostBlock.Create("video", "url"));
        Assert.Throws<DomainException>(() => PostBlock.Create("p", "  "));
        Assert.Throws<DomainException>(() => PostBlock.Create("ul", items: []));
    }

    [Fact]
    public void BlogPost_CreateAndStateTransitions_WorkAsExpected()
    {
        var post = BlogPost.Create(
            slug: "mi-primer-articulo",
            title: "Mi primer artículo",
            excerpt: "Resumen corto.",
            category: ".NET",
            publishedAt: new DateOnly(2026, 11, 12),
            readTimeMinutes: 5,
            authorSlug: "rodrigo-rivera",
            imageUrl: "/images/backend.png",
            body: [PostBlock.Paragraph("Contenido inicial.")],
            isFeatured: false,
            isPublished: false);

        Assert.Equal("mi-primer-articulo", post.Slug.Value);
        Assert.False(post.IsPublished);

        post.Publish();
        Assert.True(post.IsPublished);
        Assert.NotNull(post.UpdatedAtUtc);

        post.SetFeatured(true);
        Assert.True(post.IsFeatured);

        post.Unpublish();
        Assert.False(post.IsPublished);
    }

    [Fact]
    public void BlogPost_Create_WhenEmptyBodyOrInvalidReadTime_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            BlogPost.Create(
                "slug-valido",
                "Título",
                "Resumen",
                "React",
                new DateOnly(2026, 11, 1),
                5,
                "lucas-fuentes",
                "/images/frontend.png",
                body: []));

        Assert.Throws<DomainException>(() =>
            BlogPost.Create(
                "slug-valido",
                "Título",
                "Resumen",
                "React",
                new DateOnly(2026, 11, 1),
                0,
                "lucas-fuentes",
                "/images/frontend.png",
                body: [PostBlock.Paragraph("Texto")]));
    }
}
