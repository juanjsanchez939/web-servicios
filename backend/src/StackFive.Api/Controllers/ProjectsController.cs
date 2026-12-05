using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Projects.Dtos;
using StackFive.Application.Features.Projects.Queries.GetProjects;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetProjectsQuery(), cancellationToken);
        return Ok(response);
    }
}
