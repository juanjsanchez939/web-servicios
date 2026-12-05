using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController(HealthCheckService healthCheckService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var report = await healthCheckService.CheckHealthAsync(cancellationToken);

        var response = new HealthResponse(
            Status: report.Status.ToString(),
            TimestampUtc: DateTime.UtcNow,
            Checks: report.Entries.ToDictionary(
                entry => entry.Key,
                entry => entry.Value.Status.ToString()));

        var statusCode = report.Status == HealthStatus.Healthy
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        return StatusCode(statusCode, response);
    }

    public sealed record HealthResponse(
        string Status,
        DateTime TimestampUtc,
        IReadOnlyDictionary<string, string> Checks);
}
