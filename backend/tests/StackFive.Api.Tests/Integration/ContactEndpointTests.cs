using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Contact.Commands.SubmitContact;
using StackFive.Domain.Entities;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class ContactEndpointTests
{
    [Fact]
    public async Task PostContact_WhenValid_Returns201PersistsAndNotifies()
    {
        await using var factory = new ContactApiFactory();
        using var client = factory.CreateClient();

        var payload = new
        {
            name = "Lucía Fernández",
            email = "lucia@empresa.dev",
            company = "Empresa Dev",
            service = "ia-fullstack",
            message = "Queremos automatizar reportes internos con IA integrada a nuestro CRM.",
            consent = true,
        };

        using var response = await client.PostAsJsonAsync("/api/contact", payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<SubmitContactResponse>();
        Assert.NotNull(body);
        Assert.True(body.Ok);
        Assert.NotEqual(Guid.Empty, body.Id);
        Assert.Single(factory.Repository.Items);
        Assert.Single(factory.EmailService.Sent);
    }

    [Fact]
    public async Task PostContact_WhenInvalid_Returns400WithCamelCaseFieldErrors()
    {
        await using var factory = new ContactApiFactory();
        using var client = factory.CreateClient();

        var payload = new
        {
            name = "",
            email = "mal-email",
            company = "",
            service = "",
            message = "hola",
            consent = false,
        };

        using var response = await client.PostAsJsonAsync("/api/contact", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var errors = doc.RootElement.GetProperty("errors");

        Assert.True(errors.TryGetProperty("name", out _));
        Assert.True(errors.TryGetProperty("email", out _));
        Assert.True(errors.TryGetProperty("service", out _));
        Assert.True(errors.TryGetProperty("message", out _));
        Assert.True(errors.TryGetProperty("consent", out _));
    }

    [Fact]
    public async Task PostContact_WhenRateLimitExceeded_Returns429ProblemDetails()
    {
        await using var factory = new ContactApiFactory(contactPermitLimit: 2);
        using var client = factory.CreateClient();

        var payload = new
        {
            name = "Test Rate",
            email = "rate@empresa.dev",
            service = "frontend",
            message = "Mensaje de prueba válido con más de veinte caracteres.",
            consent = true,
        };

        using var first = await client.PostAsJsonAsync("/api/contact", payload);
        using var second = await client.PostAsJsonAsync("/api/contact", payload);
        using var third = await client.PostAsJsonAsync("/api/contact", payload);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("application/problem+json", third.Content.Headers.ContentType?.MediaType);
    }

    private sealed class ContactApiFactory(int contactPermitLimit = 30) : WebApplicationFactory<Program>
    {
        public InMemoryContactRepository Repository { get; } = new();
        public SpyEmailService EmailService { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["RateLimiting:ContactPermitLimit"] = contactPermitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    ["RateLimiting:ContactWindowSeconds"] = "60",
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IContactRepository>();
                services.RemoveAll<IUnitOfWork>();
                services.RemoveAll<IEmailService>();

                services.AddSingleton<IContactRepository>(Repository);
                services.AddSingleton<IUnitOfWork>(new NoOpUnitOfWork());
                services.AddSingleton<IEmailService>(EmailService);
            });
        }
    }

    private sealed class InMemoryContactRepository : IContactRepository
    {
        public List<ContactMessage> Items { get; } = [];

        public Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default)
        {
            Items.Add(message);
            return Task.CompletedTask;
        }

        public Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(c => c.Id == id));

        public Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(
            StackFive.Domain.Enums.ContactStatus? status,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<ContactMessage>, int)>((Items, Items.Count));
    }

    private sealed class NoOpUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(1);
    }

    private sealed class SpyEmailService : IEmailService
    {
        public List<ContactNotificationEmail> Sent { get; } = [];

        public Task SendContactNotificationAsync(
            ContactNotificationEmail notification,
            CancellationToken cancellationToken = default)
        {
            Sent.Add(notification);
            return Task.CompletedTask;
        }
    }
}
