using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;
using StackFive.Api.Controllers;
using StackFive.Api.Middlewares;
using StackFive.Application.Common.Exceptions;
using StackFive.Domain.Exceptions;
using Xunit;

namespace StackFive.Api.Tests.Integration;

public sealed class HealthAndMiddlewareTests : IClassFixture<HealthAndMiddlewareTests.ApiFactory>
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _client;

    public HealthAndMiddlewareTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyChecks_AndCorsHeaderForFrontendOrigin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
        request.Headers.Add("Origin", "http://localhost:5173");

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins));
        Assert.Contains("http://localhost:5173", origins);

        var payload = await response.Content.ReadFromJsonAsync<HealthController.HealthResponse>();
        Assert.NotNull(payload);
        Assert.Equal("Healthy", payload.Status);
        Assert.Equal("Healthy", payload.Checks["postgresql"]);
    }

    [Fact]
    public async Task ExceptionMiddleware_ValidationException_Returns400WithCamelCaseFieldErrors()
    {
        var failures = new[]
        {
            new ValidationFailure("Email", "Introduce un email válido."),
            new ValidationFailure("Message", "Añade un poco más de contexto (mínimo 20 caracteres)."),
        };

        var (statusCode, body) = await InvokeMiddlewareAsync(_ => throw new ValidationException(failures));

        Assert.Equal(StatusCodes.Status400BadRequest, statusCode);

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        Assert.Equal("Revisa los datos enviados.", root.GetProperty("title").GetString());
        Assert.Equal("Introduce un email válido.", root.GetProperty("errors").GetProperty("email")[0].GetString());
        Assert.Equal(
            "Añade un poco más de contexto (mínimo 20 caracteres).",
            root.GetProperty("errors").GetProperty("message")[0].GetString());
    }

    [Theory]
    [InlineData("domain", StatusCodes.Status400BadRequest)]
    [InlineData("notfound", StatusCodes.Status404NotFound)]
    [InlineData("conflict", StatusCodes.Status409Conflict)]
    [InlineData("unhandled", StatusCodes.Status500InternalServerError)]
    public async Task ExceptionMiddleware_MapsExceptionsToExpectedProblemDetailsStatus(
        string kind,
        int expectedStatus)
    {
        Exception exception = kind switch
        {
            "domain" => new DomainException("Regla inválida."),
            "notfound" => new NotFoundException("Recurso no encontrado."),
            "conflict" => new ConflictException("Registro duplicado."),
            _ => new InvalidOperationException("Detalle interno sensible"),
        };

        var (statusCode, body) = await InvokeMiddlewareAsync(_ => throw exception);

        Assert.Equal(expectedStatus, statusCode);
        var problem = JsonSerializer.Deserialize<ProblemDetails>(body, WebJsonOptions);
        Assert.NotNull(problem);
        Assert.Equal(expectedStatus, problem.Status);

        if (kind == "unhandled")
        {
            Assert.DoesNotContain("Detalle interno sensible", body);
        }
    }

    private static async Task<(int StatusCode, string Body)> InvokeMiddlewareAsync(RequestDelegate next)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/test";
        context.Response.Body = new MemoryStream();

        var middleware = new ExceptionHandlingMiddleware(
            next,
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        return (context.Response.StatusCode, await reader.ReadToEndAsync());
    }

    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.Configure<HealthCheckServiceOptions>(options =>
                {
                    options.Registrations.Clear();
                    options.Registrations.Add(new HealthCheckRegistration(
                        "postgresql",
                        _ => new HealthyStubCheck(),
                        failureStatus: HealthStatus.Unhealthy,
                        tags: null));
                });
            });
        }

        private sealed class HealthyStubCheck : IHealthCheck
        {
            public Task<HealthCheckResult> CheckHealthAsync(
                HealthCheckContext context,
                CancellationToken cancellationToken = default) =>
                Task.FromResult(HealthCheckResult.Healthy());
        }
    }
}
