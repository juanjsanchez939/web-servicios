using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Admin.Contacts;
using StackFive.Application.Features.Admin.Newsletter;
using StackFive.Application.Features.Admin.Posts;
using StackFive.Application.Features.Auth.Login;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.Entities;
using StackFive.Domain.Enums;
using StackFive.Domain.ValueObjects;
using StackFive.Infrastructure.Security;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class AuthAndAdminEndpointTests : IClassFixture<AuthAndAdminEndpointTests.AdminApiFactory>
{
    private readonly AdminApiFactory _factory;

    public AuthAndAdminEndpointTests(AdminApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProtectedAdminRoutes_WithoutToken_Return401ProblemDetails()
    {
        using var client = _factory.CreateClient();

        using var contactsResp = await client.GetAsync("/api/admin/contacts");
        using var postsResp = await client.GetAsync("/api/admin/posts");

        Assert.Equal(HttpStatusCode.Unauthorized, contactsResp.StatusCode);
        Assert.Equal("application/problem+json", contactsResp.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.Unauthorized, postsResp.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Returns401ProblemDetails()
    {
        using var client = _factory.CreateClient();

        using var resp = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "admin@stack-five.dev", password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        Assert.Equal("application/problem+json", resp.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task EditorRole_Gets403OnAdminOnlyRoutes_AndCanManagePostsCrud()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAndGetTokenAsync(client, "editor@stack-five.dev", "EditorPass123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var forbiddenContacts = await client.GetAsync("/api/admin/contacts");
        using var forbiddenNewsletter = await client.GetAsync("/api/admin/newsletter");

        Assert.Equal(HttpStatusCode.Forbidden, forbiddenContacts.StatusCode);
        Assert.Equal("application/problem+json", forbiddenContacts.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenNewsletter.StatusCode);

        var createPayload = new
        {
            slug = "post-creado-por-editor",
            title = "Post de Editor",
            excerpt = "Resumen de prueba",
            category = ".NET",
            publishedAt = "2026-12-05",
            readTimeMinutes = 5,
            author = "rodrigo-rivera",
            image = "/images/backend.png",
            isFeatured = false,
            isPublished = false,
            body = new[] { new PostBlockDto("p", "Contenido inicial del borrador.", null) },
        };

        using var createResp = await client.PostAsJsonAsync("/api/admin/posts", createPayload);
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<AdminPostDetailDto>();
        Assert.NotNull(created);

        using var listResp = await client.GetAsync("/api/admin/posts");
        Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
        var list = await listResp.Content.ReadFromJsonAsync<PagedResponse<AdminPostSummaryDto>>();
        Assert.NotNull(list);
        Assert.Contains(list.Items, p => p.Id == created.Id);

        using var updateResp = await client.PutAsJsonAsync(
            $"/api/admin/posts/{created.Id}",
            createPayload with { title = "Post de Editor Actualizado", isPublished = true });
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);

        using var deleteResp = await client.DeleteAsync($"/api/admin/posts/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
    }

    [Fact]
    public async Task AdminRole_CanManageContactsAndListNewsletter()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAndGetTokenAsync(client, "admin@stack-five.dev", "AdminPass123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var contactsResp = await client.GetAsync("/api/admin/contacts");
        Assert.Equal(HttpStatusCode.OK, contactsResp.StatusCode);
        var contacts = await contactsResp.Content.ReadFromJsonAsync<PagedResponse<AdminContactDto>>();
        Assert.NotNull(contacts);
        Assert.NotEmpty(contacts.Items);

        var targetId = contacts.Items[0].Id;
        using var patchResp = await client.PatchAsJsonAsync(
            $"/api/admin/contacts/{targetId}/status",
            new { status = "Reviewed" });
        Assert.Equal(HttpStatusCode.OK, patchResp.StatusCode);
        var updated = await patchResp.Content.ReadFromJsonAsync<AdminContactDto>();
        Assert.NotNull(updated);
        Assert.Equal("Reviewed", updated.Status);

        using var newsletterResp = await client.GetAsync("/api/admin/newsletter");
        Assert.Equal(HttpStatusCode.OK, newsletterResp.StatusCode);
        var subscribers = await newsletterResp.Content.ReadFromJsonAsync<PagedResponse<AdminSubscriberDto>>();
        Assert.NotNull(subscribers);
        Assert.Single(subscribers.Items);
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string email, string password)
    {
        using var resp = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var body = await resp.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        return body.AccessToken;
    }

    public sealed class AdminApiFactory : WebApplicationFactory<Program>
    {
        private const string TestSecret = "integration-test-jwt-secret-key-with-at-least-32-chars!";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Jwt:SecretKey", TestSecret);
            builder.UseSetting("Jwt:Issuer", "StackFive.Api");
            builder.UseSetting("Jwt:Audience", "StackFive.Admin");

            builder.ConfigureServices(services =>
            {
                var hasher = new Pbkdf2PasswordHasher();
                var admin = AdminUser.Create("admin@stack-five.dev", "Admin QA", hasher.Hash("AdminPass123!"), UserRole.Admin);
                var editor = AdminUser.Create("editor@stack-five.dev", "Editor QA", hasher.Hash("EditorPass123!"), UserRole.Editor);

                var sampleContact = ContactMessage.Create(
                    "Lead Prueba",
                    "lead@empresa.dev",
                    "Empresa",
                    "backend",
                    "Mensaje de prueba suficientemente largo para el backoffice.",
                    consent: true);
                var sampleSubscriber = NewsletterSubscriber.Create("sub@empresa.dev");

                services.RemoveAll<IAdminUserRepository>();
                services.RemoveAll<IContactRepository>();
                services.RemoveAll<INewsletterRepository>();
                services.RemoveAll<IBlogRepository>();
                services.RemoveAll<IUnitOfWork>();

                services.AddSingleton<IAdminUserRepository>(new InMemoryAdminUserRepo(admin, editor));
                services.AddSingleton<IContactRepository>(new InMemoryContactRepo(sampleContact));
                services.AddSingleton<INewsletterRepository>(new InMemoryNewsletterRepo(sampleSubscriber));
                services.AddSingleton<IBlogRepository>(new InMemoryBlogRepo());
                services.AddSingleton<IUnitOfWork>(new NoOpUow());
            });
        }
    }

    private sealed class InMemoryAdminUserRepo(params AdminUser[] users) : IAdminUserRepository
    {
        private readonly List<AdminUser> _users = [.. users];

        public Task<AdminUser?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.FirstOrDefault(u => u.Email == email));
    }

    private sealed class InMemoryContactRepo(params ContactMessage[] seed) : IContactRepository
    {
        private readonly List<ContactMessage> _items = [.. seed];

        public Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default)
        {
            _items.Add(message);
            return Task.CompletedTask;
        }

        public Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(c => c.Id == id));

        public Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(
            ContactStatus? status,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<ContactMessage>, int)>((_items, _items.Count));
    }

    private sealed class InMemoryNewsletterRepo(params NewsletterSubscriber[] seed) : INewsletterRepository
    {
        private readonly List<NewsletterSubscriber> _items = [.. seed];

        public Task<NewsletterSubscriber?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(s => s.Email == email));

        public Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(string token, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(s => s.UnsubscribeToken == token));

        public Task AddAsync(NewsletterSubscriber subscriber, CancellationToken cancellationToken = default)
        {
            _items.Add(subscriber);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<NewsletterSubscriber> Items, int TotalCount)> GetPagedAsync(
            bool? activeOnly,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<NewsletterSubscriber>, int)>((_items, _items.Count));
    }

    private sealed class InMemoryBlogRepo : IBlogRepository
    {
        private readonly List<BlogPost> _posts = [];

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedAsync(string? category, bool? featured, int page, int pageSize, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((_posts.Where(p => p.IsPublished).ToArray(), _posts.Count(p => p.IsPublished)));

        public Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<BlogPost?> GetPublishedBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_posts.FirstOrDefault(p => p.IsPublished && p.Slug == slug));

        public Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(BlogPost current, int limit, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<BlogPost>>([]);

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((_posts.ToArray(), _posts.Count));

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

    private sealed class NoOpUow : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
    }
}
