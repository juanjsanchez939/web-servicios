using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;
using StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class NewsletterEndpointTests
{
    [Fact]
    public async Task PostNewsletter_FirstReturns201_DuplicateReturns200Idempotent()
    {
        await using var factory = new NewsletterApiFactory();
        using var client = factory.CreateClient();

        using var firstResp = await client.PostAsJsonAsync("/api/newsletter", new { email = "Ana@Empresa.dev" });
        using var secondResp = await client.PostAsJsonAsync("/api/newsletter", new { email = "ana@empresa.dev" });

        Assert.Equal(HttpStatusCode.Created, firstResp.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResp.StatusCode);

        var first = await firstResp.Content.ReadFromJsonAsync<SubscribeNewsletterResponse>();
        var second = await secondResp.Content.ReadFromJsonAsync<SubscribeNewsletterResponse>();

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.True(first.Ok);
        Assert.False(first.AlreadySubscribed);
        Assert.True(second.Ok);
        Assert.True(second.AlreadySubscribed);
        Assert.Equal(first.Id, second.Id);
        Assert.Single(factory.Repository.Items);
    }

    [Fact]
    public async Task PostNewsletter_WhenInvalidEmail_Returns400ValidationProblemDetails()
    {
        await using var factory = new NewsletterApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/newsletter", new { email = "no-valido" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        Assert.True(doc.RootElement.GetProperty("errors").TryGetProperty("email", out _));
    }

    [Fact]
    public async Task PostUnsubscribe_Returns200WhenFound_And404WhenUnknown()
    {
        await using var factory = new NewsletterApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/newsletter", new { email = "baja@empresa.dev" });
        var token = factory.Repository.Items[0].UnsubscribeToken;

        using var okResp = await client.PostAsJsonAsync("/api/newsletter/unsubscribe", new { token });
        using var notFoundResp = await client.PostAsJsonAsync("/api/newsletter/unsubscribe", new { token = "desconocido" });

        Assert.Equal(HttpStatusCode.OK, okResp.StatusCode);
        var okBody = await okResp.Content.ReadFromJsonAsync<UnsubscribeNewsletterResponse>();
        Assert.NotNull(okBody);
        Assert.True(okBody.Ok);
        Assert.False(factory.Repository.Items[0].IsActive);

        Assert.Equal(HttpStatusCode.NotFound, notFoundResp.StatusCode);
        Assert.Equal("application/problem+json", notFoundResp.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PostNewsletter_WhenRateLimitExceeded_Returns429ProblemDetails()
    {
        await using var factory = new NewsletterApiFactory(newsletterPermitLimit: 2);
        using var client = factory.CreateClient();

        using var first = await client.PostAsJsonAsync("/api/newsletter", new { email = "u1@empresa.dev" });
        using var second = await client.PostAsJsonAsync("/api/newsletter", new { email = "u2@empresa.dev" });
        using var third = await client.PostAsJsonAsync("/api/newsletter", new { email = "u3@empresa.dev" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("application/problem+json", third.Content.Headers.ContentType?.MediaType);
    }

    private sealed class NewsletterApiFactory(int newsletterPermitLimit = 30) : WebApplicationFactory<Program>
    {
        public InMemoryNewsletterRepository Repository { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["RateLimiting:NewsletterPermitLimit"] = newsletterPermitLimit.ToString(CultureInfo.InvariantCulture),
                    ["RateLimiting:NewsletterWindowSeconds"] = "60",
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<INewsletterRepository>();
                services.RemoveAll<IUnitOfWork>();

                services.AddSingleton<INewsletterRepository>(Repository);
                services.AddSingleton<IUnitOfWork>(new NoOpUnitOfWork());
            });
        }
    }

    private sealed class InMemoryNewsletterRepository : INewsletterRepository
    {
        public List<NewsletterSubscriber> Items { get; } = [];

        public Task<NewsletterSubscriber?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(s => s.Email == email));

        public Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(string token, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(s => s.UnsubscribeToken == token));

        public Task AddAsync(NewsletterSubscriber subscriber, CancellationToken cancellationToken = default)
        {
            Items.Add(subscriber);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<NewsletterSubscriber> Items, int TotalCount)> GetPagedAsync(
            bool? activeOnly,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<NewsletterSubscriber>, int)>((Items, Items.Count));
    }

    private sealed class NoOpUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(1);
    }
}
