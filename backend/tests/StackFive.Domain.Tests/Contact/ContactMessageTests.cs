using StackFive.Domain.Entities;
using StackFive.Domain.Enums;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Domain.Tests.Contact;

public sealed class ContactMessageTests
{
    [Fact]
    public void Email_Create_NormalizesTrimAndLowercase()
    {
        var email = Email.Create("  Ana.Lopez@Empresa.COM  ");

        Assert.Equal("ana.lopez@empresa.com", email.Value);
        Assert.True(Email.IsValid("ana@empresa.com"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no-es-un-email")]
    [InlineData("sin-tld@empresa")]
    public void Email_Create_WhenInvalid_ThrowsDomainException(string invalidEmail)
    {
        Assert.Throws<DomainException>(() => Email.Create(invalidEmail));
        Assert.False(Email.IsValid(invalidEmail));
    }

    [Theory]
    [InlineData("frontend")]
    [InlineData("backend")]
    [InlineData("devops")]
    [InlineData("ia-fullstack")]
    [InlineData("analisis")]
    [InlineData("  BACKEND  ")]
    public void ServiceSlug_Create_AcceptsAllowedSlugs(string rawSlug)
    {
        var slug = ServiceSlug.Create(rawSlug);

        Assert.Equal(rawSlug.Trim().ToLowerInvariant(), slug.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("marketing")]
    [InlineData("otro")]
    public void ServiceSlug_Create_WhenUnknown_ThrowsDomainException(string rawSlug)
    {
        Assert.Throws<DomainException>(() => ServiceSlug.Create(rawSlug));
    }

    [Fact]
    public void ContactMessage_Create_ValidatesAndNormalizesFields()
    {
        var contact = ContactMessage.Create(
            name: "  Ana López  ",
            email: "Ana@Empresa.COM",
            company: "  ",
            service: "backend",
            message: "  Necesitamos construir una API en .NET 10 para nuestro portal.  ",
            consent: true);

        Assert.Equal("Ana López", contact.Name);
        Assert.Equal("ana@empresa.com", contact.Email.Value);
        Assert.Null(contact.Company);
        Assert.Equal("backend", contact.Service.Value);
        Assert.Equal(ContactStatus.New, contact.Status);
        Assert.True(contact.Consent);

        contact.MarkAsReviewed();
        Assert.Equal(ContactStatus.Reviewed, contact.Status);
        Assert.NotNull(contact.UpdatedAtUtc);

        contact.MarkAsReplied();
        Assert.Equal(ContactStatus.Replied, contact.Status);

        contact.Archive();
        Assert.Equal(ContactStatus.Archived, contact.Status);
    }

    [Fact]
    public void ContactMessage_Create_WhenConsentIsFalse_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            ContactMessage.Create(
                "Ana",
                "ana@empresa.com",
                null,
                "frontend",
                "Mensaje suficientemente largo para pasar el mínimo.",
                consent: false));
    }

    [Fact]
    public void ContactMessage_Create_WhenMessageTooShort_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            ContactMessage.Create(
                "Ana",
                "ana@empresa.com",
                null,
                "frontend",
                "Muy corto",
                consent: true));
    }
}
