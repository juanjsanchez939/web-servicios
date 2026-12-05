using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Application.Features.Blog.Queries.GetPostBySlug;
using StackFive.Application.Features.Blog.Queries.GetPosts;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Application.Tests.Features.Blog;

public sealed class BlogQueriesTests
{
    private sealed class FakeBlogRepository(IEnumerable<BlogPost> seed) : IBlogRepository
    {
        private readonly List<BlogPost> _posts = [.. seed];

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

            var ordered = query.OrderByDescending(p => p.PublishedAt).ToList();
            var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
            return Task.FromResult<(IReadOnlyList<BlogPost>, int)>((items, ordered.Count));
        }

        public Task<IReadOnlyList<string>> GetPublishedCategoriesAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<string> categories = _posts
                .Where(p => p.IsPublished)
                .Select(p => p.Category)
                .Distinct(StringComparer.Ordinal)
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToArray();
            return Task.FromResult(categories);
        }

        public Task<BlogPost?> GetPublishedBySlugAsync(Slug slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_posts.FirstOrDefault(p => p.IsPublished && p.Slug == slug));

        public Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(
            BlogPost current,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var sameCategory = _posts
                .Where(p => p.IsPublished && p.Id != current.Id && p.Category == current.Category)
                .OrderByDescending(p => p.PublishedAt);
            var others = _posts
                .Where(p => p.IsPublished && p.Id != current.Id && p.Category != current.Category)
                .OrderByDescending(p => p.PublishedAt);

            IReadOnlyList<BlogPost> related = sameCategory.Concat(others).Take(limit).ToArray();
            return Task.FromResult(related);
        }

        public Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetAllPagedAsync(
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<BlogPost>, int)>((_posts.Skip((page - 1) * pageSize).Take(pageSize).ToArray(), _posts.Count));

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

    private static BlogPost MakePost(
        string slug,
        string category,
        DateOnly date,
        bool featured = false,
        bool published = true) =>
        BlogPost.Create(
            slug,
            $"Título {slug}",
            $"Resumen {slug}",
            category,
            date,
            6,
            "rodrigo-rivera",
            "/images/backend.png",
            [PostBlock.Paragraph("Contenido del artículo.")],
            isFeatured: featured,
            isPublished: published);

    [Fact]
    public void PostMapper_FormatsSpanishDateAndReadTime()
    {
        var formatted = PostMapper.FormatSpanishDate(new DateOnly(2026, 11, 12));

        Assert.Equal("12 nov 2026", formatted);
    }

    [Fact]
    public async Task GetPostsHandler_FiltersCategoryTreatsTodosAsAllAndPaginates()
    {
        var repo = new FakeBlogRepository(
        [
            MakePost("post-1", "React", new DateOnly(2026, 11, 12), featured: true),
            MakePost("post-2", ".NET", new DateOnly(2026, 10, 28)),
            MakePost("post-3", "React", new DateOnly(2026, 9, 2)),
            MakePost("borrador", "React", new DateOnly(2026, 12, 1), published: false),
        ]);
        var handler = new GetPostsQueryHandler(repo);

        var all = await handler.Handle(new GetPostsQuery(Category: "Todos", Page: 1, PageSize: 2), CancellationToken.None);
        var onlyReact = await handler.Handle(new GetPostsQuery(Category: "React"), CancellationToken.None);

        Assert.Equal(3, all.TotalCount);
        Assert.Equal(2, all.TotalPages);
        Assert.Equal(2, all.Items.Count);
        Assert.Equal(["Todos", ".NET", "React"], all.Categories);

        Assert.Equal(2, onlyReact.TotalCount);
        Assert.All(onlyReact.Items, item => Assert.Equal("React", item.Category));
    }

    [Fact]
    public async Task GetPostBySlugHandler_ReturnsDetailWithRelatedPrioritizingSameCategory()
    {
        var repo = new FakeBlogRepository(
        [
            MakePost("react-1", "React", new DateOnly(2026, 11, 12), featured: true),
            MakePost("dotnet-1", ".NET", new DateOnly(2026, 10, 28)),
            MakePost("react-2", "React", new DateOnly(2026, 9, 2)),
            MakePost("devops-1", "DevOps", new DateOnly(2026, 8, 14)),
        ]);
        var handler = new GetPostBySlugQueryHandler(repo);

        var detail = await handler.Handle(new GetPostBySlugQuery("react-1", RelatedLimit: 2), CancellationToken.None);

        Assert.Equal("react-1", detail.Slug);
        Assert.Equal("12 nov 2026", detail.Date);
        Assert.Equal("6 min", detail.ReadTime);
        Assert.Single(detail.Body);
        Assert.Equal(2, detail.Related.Count);
        Assert.Equal("react-2", detail.Related[0].Slug);
        Assert.Equal("dotnet-1", detail.Related[1].Slug);
    }

    [Fact]
    public async Task GetPostBySlugHandler_WhenNotFoundOrUnpublished_ThrowsNotFoundException()
    {
        var repo = new FakeBlogRepository(
        [
            MakePost("borrador", ".NET", new DateOnly(2026, 11, 1), published: false),
        ]);
        var handler = new GetPostBySlugQueryHandler(repo);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new GetPostBySlugQuery("borrador"), CancellationToken.None));
    }

    [Fact]
    public void Validators_RejectInvalidPaginationAndInvalidSlug()
    {
        var listValidator = new GetPostsQueryValidator();
        var detailValidator = new GetPostBySlugQueryValidator();

        Assert.False(listValidator.Validate(new GetPostsQuery(Page: 0, PageSize: 100)).IsValid);
        Assert.False(detailValidator.Validate(new GetPostBySlugQuery("SLUG CON ESPACIOS")).IsValid);
    }
}
