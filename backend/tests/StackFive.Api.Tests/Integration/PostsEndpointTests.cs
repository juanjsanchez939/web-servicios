using System.Net;
using System.Net.Http.Json;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Application.Features.Blog.Queries.GetPosts;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class PostsEndpointTests : IClassFixture<PostsEndpointTests.BlogApiFactory>
{
    private readonly HttpClient _client;

    public PostsEndpointTests(BlogApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPosts_ReturnsPublishedListAndCategories()
    {
        using var response = await _client.GetAsync("/api/posts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<GetPostsResponse>();
        Assert.NotNull(payload);
        Assert.Equal(2, payload.TotalCount);
        Assert.Equal(2, payload.Items.Count);
        Assert.Contains("Todos", payload.Categories);
        Assert.Contains("React", payload.Categories);
        Assert.Contains(".NET", payload.Categories);
    }

    [Fact]
    public async Task GetPosts_WithCategoryAndFeaturedFilters_FiltersResults()
    {
        using var response = await _client.GetAsync("/api/posts?category=React&featured=true");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<GetPostsResponse>();
        Assert.NotNull(payload);
        Assert.Single(payload.Items);
        Assert.Equal("react-que-va-a-crecer", payload.Items[0].Slug);
    }

    [Fact]
    public async Task GetPosts_WhenPageInvalid_Returns400ValidationProblemDetails()
    {
        using var response = await _client.GetAsync("/api/posts?page=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetPostBySlug_WhenExists_Returns200WithBodyAndRelated()
    {
        using var response = await _client.GetAsync("/api/posts/react-que-va-a-crecer");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var detail = await response.Content.ReadFromJsonAsync<PostDetailDto>();
        Assert.NotNull(detail);
        Assert.Equal("react-que-va-a-crecer", detail.Slug);
        Assert.NotEmpty(detail.Body);
        Assert.Single(detail.Related);
        Assert.Equal("apis-dotnet-antes-de-exponer", detail.Related[0].Slug);
    }

    [Fact]
    public async Task GetPostBySlug_WhenNotFound_Returns404ProblemDetails()
    {
        using var response = await _client.GetAsync("/api/posts/articulo-inexistente");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    public sealed class BlogApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IBlogRepository>();
                services.AddSingleton<IBlogRepository>(new InMemoryBlogRepository());
            });
        }
    }

    private sealed class InMemoryBlogRepository : IBlogRepository
    {
        private readonly List<BlogPost> _posts =
        [
            BlogPost.Create(
                "react-que-va-a-crecer",
                "Cómo estructuramos una app React que va a crecer",
                "Decisiones clave antes del primer componente.",
                "React",
                new DateOnly(2026, 11, 12),
                6,
                "lucas-fuentes",
                "/images/frontend.png",
                [PostBlock.Paragraph("Primer párrafo."), PostBlock.H2("Sección")],
                isFeatured: true),
            BlogPost.Create(
                "apis-dotnet-antes-de-exponer",
                "APIs en .NET: lo que revisamos antes de exponer un endpoint",
                "Contratos, errores y autorización.",
                ".NET",
                new DateOnly(2026, 10, 28),
                7,
                "rodrigo-rivera",
                "/images/backend.png",
                [PostBlock.Paragraph("Un endpoint es una promesa pública.")]),
        ];

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedAsync(
            string? category,
            bool? featured,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _posts.Where(p => p.IsPublished);
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase));
            }
            if (featured.HasValue)
            {
                query = query.Where(p => p.IsFeatured == featured.Value);
            }
            var list = query.OrderByDescending(p => p.PublishedAt).ToList();
            return Task.FromResult<(IReadOnlyList<BlogPost>, int)>((list.Skip((page - 1) * pageSize).Take(pageSize).ToArray(), list.Count));
        }

        public Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<string> cats = _posts.Select(p => p.Category).Distinct().OrderBy(c => c).ToArray();
            return Task.FromResult(cats);
        }

        public Task<BlogPost?> GetPublishedBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_posts.FirstOrDefault(p => p.IsPublished && p.Slug == slug));

        public Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(
            BlogPost current,
            int limit,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<BlogPost> rel = _posts.Where(p => p.Id != current.Id).Take(limit).ToArray();
            return Task.FromResult(rel);
        }

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((_posts, _posts.Count));

        public Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_posts.FirstOrDefault(p => p.Id == id));

        public Task<bool> ExistsBySlugAsync(Slug slug, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(_posts.Any(p => p.Slug == slug && (!excludeId.HasValue || p.Id != excludeId.Value)));

        public Task AddAsync(BlogPost post, CancellationToken cancellationToken = default)
        {
            _posts.Add(post);
            return Task.CompletedTask;
        }

        public void Remove(BlogPost post) => _posts.Remove(post);
    }
}
