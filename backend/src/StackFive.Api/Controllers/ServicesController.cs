using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Services.Dtos;
using StackFive.Application.Features.Services.Queries.GetServiceBySlug;
using StackFive.Application.Features.Services.Queries.GetServiceFaqs;
using StackFive.Application.Features.Services.Queries.GetServices;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServicesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetServicesQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("faq")]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceFaqDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFaqs(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetServiceFaqsQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{slug}")]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetServiceBySlugQuery(slug), cancellationToken);
        return Ok(response);
    }
}
