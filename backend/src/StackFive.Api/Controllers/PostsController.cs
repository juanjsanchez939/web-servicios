using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Application.Features.Blog.Queries.GetPostBySlug;
using StackFive.Application.Features.Blog.Queries.GetPosts;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PostsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(GetPostsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPosts(
        [FromQuery] string? category = null,
        [FromQuery] bool? featured = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPostsQuery(category, featured, page, pageSize);
        var response = await sender.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{slug}")]
    [EnableRateLimiting("public")]
    [ProducesResponseType(typeof(PostDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(
        string slug,
        [FromQuery] int relatedLimit = 3,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPostBySlugQuery(slug, relatedLimit);
        var response = await sender.Send(query, cancellationToken);

        return Ok(response);
    }
}
