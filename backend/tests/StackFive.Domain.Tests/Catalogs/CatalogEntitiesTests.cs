using StackFive.Domain.Entities;
using StackFive.Domain.Exceptions;
using Xunit;

namespace StackFive.Domain.Tests.Catalogs;

public sealed class CatalogEntitiesTests
{
    [Fact]
    public void ServiceOffering_Create_ValidatesListsAndTrimsFields()
    {
        var service = ServiceOffering.Create(
            slug: "  Backend ",
            title: " Backend y APIs ",
            shortTitle: "Backend",
            excerpt: "Servicios en .NET",
            icon: "database",
            imageUrl: "/images/backend.png",
            idealFor: "Productos complejos",
            duration: "4–8 semanas",
            summary: "Resumen del servicio.",
            features: [" APIs HTTP ", "  "],
            deliverables: ["OpenAPI"],
            stack: [".NET", "PostgreSQL"],
            displayOrder: 2);

        Assert.Equal("backend", service.Slug.Value);
        Assert.Equal("Backend y APIs", service.Title);
        Assert.Equal(["APIs HTTP"], service.Features);
        Assert.True(service.IsActive);

        service.Deactivate();
        Assert.False(service.IsActive);
        Assert.NotNull(service.UpdatedAtUtc);
    }

    [Fact]
    public void ServiceOffering_Create_WhenEmptyFeatures_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            ServiceOffering.Create(
                "backend",
                "Backend",
                "Backend",
                "Excerpt",
                "database",
                "/images/backend.png",
                "Ideal",
                "4 semanas",
                "Resumen",
                features: [],
                deliverables: ["API"],
                stack: [".NET"]));
    }

    [Fact]
    public void ServiceFaq_Create_ValidatesRequiredFields()
    {
        var faq = ServiceFaq.Create("precio", "¿Cómo fijas el precio?", "Por alcance y fases.", 2);

        Assert.Equal("precio", faq.Code.Value);
        Assert.Throws<DomainException>(() => ServiceFaq.Create("precio", " ", "Respuesta"));
    }

    [Fact]
    public void TeamMember_Create_ValidatesAndNormalizes()
    {
        var member = TeamMember.Create(
            "rodrigo-rivera",
            "Rodrigo Rivera",
            "Backend Engineer · .NET",
            "Backend",
            "/images/role-backend.png",
            "Diseña servicios y modelos de datos.",
            skills: ["APIs HTTP"],
            tools: [".NET"],
            contributions: ["Contratos documentados"],
            displayOrder: 2);

        Assert.Equal("rodrigo-rivera", member.Slug.Value);
        Assert.Throws<DomainException>(() =>
            TeamMember.Create(
                "rodrigo-rivera",
                "Rodrigo",
                "Backend",
                "Backend",
                "/images/role-backend.png",
                "Bio",
                skills: [],
                tools: [".NET"],
                contributions: ["Aporte"]));
    }

    [Fact]
    public void Project_Create_AllowsOptionalRichFieldsAndEmptyStack()
    {
        var minimal = Project.Create("portal-de-clientes", "  Portal de clientes  ");
        var rich = Project.Create(
            "panel-operaciones",
            "Panel de operaciones",
            summary: "Tablero en tiempo real.",
            client: "Acme",
            result: "-40% tiempo operativo",
            imageUrl: "/images/backend.png",
            stack: ["React", ".NET"]);

        Assert.Equal("Portal de clientes", minimal.Title);
        Assert.Null(minimal.Summary);
        Assert.Empty(minimal.Stack);

        Assert.Equal("Acme", rich.Client);
        Assert.Equal(["React", ".NET"], rich.Stack);
        Assert.Throws<DomainException>(() => Project.Create("slug-ok", "  "));
    }
}
