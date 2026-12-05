using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Team.Dtos;
using StackFive.Application.Features.Team.Queries.GetTeam;
using StackFive.Application.Features.Team.Queries.GetTeamMemberBySlug;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TeamController(ISender sender) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(IReadOnlyList<TeamMemberDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetTeamQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{slug}")]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(TeamMemberDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetTeamMemberBySlugQuery(slug), cancellationToken);
        return Ok(response);
    }
}
