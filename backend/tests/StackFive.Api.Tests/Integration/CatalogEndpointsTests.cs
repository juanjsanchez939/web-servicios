using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Projects.Dtos;
using StackFive.Application.Features.Services.Dtos;
using StackFive.Application.Features.Team.Dtos;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class CatalogEndpointsTests : IClassFixture<CatalogEndpointsTests.CatalogApiFactory>
{
    private readonly HttpClient _client;

    public CatalogEndpointsTests(CatalogApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetServices_AndFaq_AndBySlug_ReturnExpectedResponses()
    {
        using var listResp = await _client.GetAsync("/api/services");
        using var faqResp = await _client.GetAsync("/api/services/faq");
        using var detailResp = await _client.GetAsync("/api/services/backend");
        using var notFoundResp = await _client.GetAsync("/api/services/desconocido");

        Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, faqResp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, detailResp.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notFoundResp.StatusCode);

        var services = await listResp.Content.ReadFromJsonAsync<ServiceDto[]>();
        var faqs = await faqResp.Content.ReadFromJsonAsync<ServiceFaqDto[]>();
        var detail = await detailResp.Content.ReadFromJsonAsync<ServiceDto>();

        Assert.NotNull(services);
        Assert.Single(services);
        Assert.NotNull(faqs);
        Assert.Single(faqs);
        Assert.Equal("precio", faqs[0].Id);
        Assert.NotNull(detail);
        Assert.Equal("backend", detail.Slug);
    }

    [Fact]
    public async Task GetTeam_AndBySlug_AndProjects_ReturnExpectedResponses()
    {
        using var teamResp = await _client.GetAsync("/api/team");
        using var memberResp = await _client.GetAsync("/api/team/rodrigo-rivera");
        using var missingMemberResp = await _client.GetAsync("/api/team/nadie");
        using var projectsResp = await _client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.OK, teamResp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberResp.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingMemberResp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, projectsResp.StatusCode);

        var team = await teamResp.Content.ReadFromJsonAsync<TeamMemberDto[]>();
        var member = await memberResp.Content.ReadFromJsonAsync<TeamMemberDto>();
        var projects = await projectsResp.Content.ReadFromJsonAsync<ProjectDto[]>();

        Assert.NotNull(team);
        Assert.Single(team);
        Assert.NotNull(member);
        Assert.Equal("Rodrigo Rivera", member.Name);
        Assert.NotNull(projects);
        Assert.Single(projects);
        Assert.Equal("Portal de clientes", projects[0].Title);
    }

    public sealed class CatalogApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IServiceCatalogRepository>();
                services.RemoveAll<ITeamRepository>();
                services.RemoveAll<IProjectRepository>();

                services.AddSingleton<IServiceCatalogRepository>(new InMemoryServiceCatalogRepository());
                services.AddSingleton<ITeamRepository>(new InMemoryTeamRepository());
                services.AddSingleton<IProjectRepository>(new InMemoryProjectRepository());
            });
        }
    }

    private sealed class InMemoryServiceCatalogRepository : IServiceCatalogRepository
    {
        private readonly List<ServiceOffering> _services =
        [
            ServiceOffering.Create(
                "backend",
                "Backend y APIs",
                "Backend",
                "Servicios en .NET",
                "database",
                "/images/backend.png",
                "Productos con reglas de negocio",
                "4–8 semanas",
                "Resumen",
                ["APIs HTTP"],
                ["OpenAPI"],
                [".NET", "PostgreSQL"],
                displayOrder: 1),
        ];

        private readonly List<ServiceFaq> _faqs =
        [
            ServiceFaq.Create("precio", "¿Cómo fijas el precio?", "Por alcance y fases.", 1),
        ];

        public Task<IReadOnlyList<ServiceOffering>> GetActiveServicesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ServiceOffering>>(_services);

        public Task<ServiceOffering?> GetActiveBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_services.FirstOrDefault(s => s.Slug == slug));

        public Task<IReadOnlyList<ServiceFaq>> GetActiveFaqsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ServiceFaq>>(_faqs);
    }

    private sealed class InMemoryTeamRepository : ITeamRepository
    {
        private readonly List<TeamMember> _members =
        [
            TeamMember.Create(
                "rodrigo-rivera",
                "Rodrigo Rivera",
                "Backend Engineer · .NET",
                "Backend",
                "/images/role-backend.png",
                "Diseña APIs sólidas.",
                ["APIs HTTP"],
                [".NET"],
                ["Contratos documentados"],
                displayOrder: 1),
        ];

        public Task<IReadOnlyList<TeamMember>> GetActiveMembersAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TeamMember>>(_members);

        public Task<TeamMember?> GetActiveBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_members.FirstOrDefault(m => m.Slug == slug));
    }

    private sealed class InMemoryProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects =
        [
            Project.Create("portal-de-clientes", "Portal de clientes", displayOrder: 1),
        ];

        public Task<IReadOnlyList<Project>> GetPublishedProjectsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Project>>(_projects);
    }
}
