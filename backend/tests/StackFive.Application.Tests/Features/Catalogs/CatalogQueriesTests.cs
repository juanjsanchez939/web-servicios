using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Projects.Queries.GetProjects;
using StackFive.Application.Features.Services.Queries.GetServiceBySlug;
using StackFive.Application.Features.Services.Queries.GetServiceFaqs;
using StackFive.Application.Features.Services.Queries.GetServices;
using StackFive.Application.Features.Team.Queries.GetTeam;
using StackFive.Application.Features.Team.Queries.GetTeamMemberBySlug;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Application.Tests.Features.Catalogs;

public sealed class CatalogQueriesTests
{
    private sealed class FakeServiceCatalogRepository : IServiceCatalogRepository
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

    private sealed class FakeTeamRepository : ITeamRepository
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

    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects =
        [
            Project.Create("portal-de-clientes", "Portal de clientes", displayOrder: 1),
        ];

        public Task<IReadOnlyList<Project>> GetPublishedProjectsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Project>>(_projects);
    }

    [Fact]
    public async Task ServicesQueries_ReturnMappedDtosAndThrowNotFoundWhenMissing()
    {
        var repo = new FakeServiceCatalogRepository();

        var list = await new GetServicesQueryHandler(repo).Handle(new GetServicesQuery(), CancellationToken.None);
        var detail = await new GetServiceBySlugQueryHandler(repo).Handle(new GetServiceBySlugQuery("backend"), CancellationToken.None);
        var faqs = await new GetServiceFaqsQueryHandler(repo).Handle(new GetServiceFaqsQuery(), CancellationToken.None);

        Assert.Single(list);
        Assert.Equal("backend", detail.Slug);
        Assert.Single(faqs);
        Assert.Equal("precio", faqs[0].Id);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            new GetServiceBySlugQueryHandler(repo).Handle(new GetServiceBySlugQuery("inexistente"), CancellationToken.None));
    }

    [Fact]
    public async Task TeamAndProjectQueries_ReturnMappedDtosAndThrowNotFoundWhenMissing()
    {
        var teamRepo = new FakeTeamRepository();
        var projectRepo = new FakeProjectRepository();

        var team = await new GetTeamQueryHandler(teamRepo).Handle(new GetTeamQuery(), CancellationToken.None);
        var member = await new GetTeamMemberBySlugQueryHandler(teamRepo)
            .Handle(new GetTeamMemberBySlugQuery("rodrigo-rivera"), CancellationToken.None);
        var projects = await new GetProjectsQueryHandler(projectRepo)
            .Handle(new GetProjectsQuery(), CancellationToken.None);

        Assert.Single(team);
        Assert.Equal("Rodrigo Rivera", member.Name);
        Assert.Single(projects);
        Assert.Equal("Portal de clientes", projects[0].Title);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            new GetTeamMemberBySlugQueryHandler(teamRepo)
                .Handle(new GetTeamMemberBySlugQuery("no-existe"), CancellationToken.None));
    }

    [Fact]
    public void SlugValidators_RejectInvalidSlugs()
    {
        Assert.False(new GetServiceBySlugQueryValidator().Validate(new GetServiceBySlugQuery("SLUG MAL")).IsValid);
        Assert.False(new GetTeamMemberBySlugQueryValidator().Validate(new GetTeamMemberBySlugQuery("SLUG_MAL")).IsValid);
    }
}
