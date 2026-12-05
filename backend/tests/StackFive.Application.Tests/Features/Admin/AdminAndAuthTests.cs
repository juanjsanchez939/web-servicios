using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Auth.Commands.Login;
using StackFive.Application.Features.Blog.Commands.CreatePost;
using StackFive.Application.Features.Blog.Commands.DeletePost;
using StackFive.Application.Features.Blog.Commands.UpdatePost;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Application.Features.Contact.Commands.UpdateContactStatus;
using StackFive.Domain.Entities;
using StackFive.Domain.Enums;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Application.Tests.Features.Admin;

public sealed class AdminAndAuthTests
{
    private sealed class FakeAdminUserRepository(params AdminUser[] users) : IAdminUserRepository
    {
        private readonly List<AdminUser> _users = [.. users];

        public Task<AdminUser?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.FirstOrDefault(u => u.Email == email));
    }

    private sealed class PlainTestHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";
        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
    }

    private sealed class StubJwtGenerator : IJwtTokenGenerator
    {
        public JwtTokenResult Generate(AdminUser user) =>
            new($"jwt-for-{user.Role}", DateTime.UtcNow.AddHours(1));
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeContactRepo(params ContactMessage[] seed) : IContactRepository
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
            CancellationToken cancellationToken = default)
        {
            var filtered = status.HasValue ? _items.Where(c => c.Status == status.Value).ToList() : _items;
            return Task.FromResult<(IReadOnlyList<ContactMessage>, int)>((filtered, filtered.Count));
        }
    }

    private sealed class FakeBlogRepo : IBlogRepository
    {
        public List<BlogPost> Posts { get; } = [];

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPublishedAsync(string? category, bool? featured, int page, int pageSize, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((Posts.Where(p => p.IsPublished).ToArray(), Posts.Count(p => p.IsPublished)));

        public Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<BlogPost?> GetPublishedBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(Posts.FirstOrDefault(p => p.IsPublished && p.Slug == slug));

        public Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(BlogPost current, int limit, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<BlogPost>>([]);

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((Posts.ToArray(), Posts.Count));

        public Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Posts.FirstOrDefault(p => p.Id == id));

        public Task<bool> ExistsBySlugAsync(Slug slug, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(Posts.Any(p => p.Slug == slug && (!excludeId.HasValue || p.Id != excludeId.Value)));

        public Task AddAsync(BlogPost post, CancellationToken cancellationToken = default)
        {
            Posts.Add(post);
            return Task.CompletedTask;
        }

        public void Remove(BlogPost post) => Posts.Remove(post);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken_AndRejectsWrongPasswordOrInactiveUser()
    {
        var active = AdminUser.Create("admin@stack-five.dev", "Admin", "hashed:secret", UserRole.Admin);
        var inactive = AdminUser.Create("old@stack-five.dev", "Old", "hashed:secret", UserRole.Editor, isActive: false);
        var uow = new FakeUnitOfWork();
        var handler = new LoginCommandHandler(
            new FakeAdminUserRepository(active, inactive),
            new PlainTestHasher(),
            new StubJwtGenerator(),
            uow);

        var ok = await handler.Handle(new LoginCommand("admin@stack-five.dev", "secret"), CancellationToken.None);

        Assert.Equal("jwt-for-Admin", ok.AccessToken);
        Assert.Equal("Admin", ok.Role);
        Assert.Equal(1, uow.SaveCount);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            handler.Handle(new LoginCommand("admin@stack-five.dev", "wrong"), CancellationToken.None));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            handler.Handle(new LoginCommand("old@stack-five.dev", "secret"), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateContactStatus_UpdatesStatusAndThrowsWhenNotFound()
    {
        var contact = ContactMessage.Create(
            "Ana",
            "ana@empresa.dev",
            null,
            "backend",
            "Consulta técnica suficientemente larga para pasar el mínimo.",
            consent: true);
        var repo = new FakeContactRepo(contact);
        var uow = new FakeUnitOfWork();
        var handler = new UpdateContactStatusCommandHandler(repo, uow);

        var updated = await handler.Handle(new UpdateContactStatusCommand(contact.Id, "Replied"), CancellationToken.None);

        Assert.Equal("Replied", updated.Status);
        Assert.Equal(1, uow.SaveCount);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new UpdateContactStatusCommand(Guid.NewGuid(), "Archived"), CancellationToken.None));
    }

    [Fact]
    public async Task AdminPostCrud_CreatesRejectsDuplicateSlugUpdatesAndDeletes()
    {
        var repo = new FakeBlogRepo();
        var uow = new FakeUnitOfWork();
        var body = new[] { new PostBlockDto("p", "Contenido de prueba.", null) };

        var created = await new CreatePostCommandHandler(repo, uow).Handle(
            new CreatePostCommand(
                "nuevo-post",
                "Nuevo Post",
                "Resumen",
                ".NET",
                new DateOnly(2026, 12, 5),
                5,
                "rodrigo-rivera",
                "/images/backend.png",
                false,
                false,
                body),
            CancellationToken.None);

        Assert.Equal("nuevo-post", created.Slug);
        Assert.False(created.IsPublished);

        await Assert.ThrowsAsync<ConflictException>(() =>
            new CreatePostCommandHandler(repo, uow).Handle(
                new CreatePostCommand(
                    "nuevo-post",
                    "Duplicado",
                    "Resumen",
                    ".NET",
                    new DateOnly(2026, 12, 5),
                    5,
                    "rodrigo-rivera",
                    "/images/backend.png",
                    false,
                    true,
                    body),
                CancellationToken.None));

        var updated = await new UpdatePostCommandHandler(repo, uow).Handle(
            new UpdatePostCommand(
                created.Id,
                "nuevo-post-editado",
                "Editado",
                "Resumen editado",
                ".NET",
                new DateOnly(2026, 12, 5),
                6,
                "rodrigo-rivera",
                "/images/backend.png",
                true,
                true,
                body),
            CancellationToken.None);

        Assert.Equal("nuevo-post-editado", updated.Slug);
        Assert.True(updated.IsPublished);

        await new DeletePostCommandHandler(repo, uow).Handle(new DeletePostCommand(created.Id), CancellationToken.None);
        Assert.Empty(repo.Posts);
    }
}
