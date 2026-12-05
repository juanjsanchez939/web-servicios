using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Blog.Commands.CreatePost;
using StackFive.Application.Features.Blog.Commands.DeletePost;
using StackFive.Application.Features.Blog.Commands.UpdatePost;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Application.Features.Blog.Queries.GetAdminPosts;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/admin/posts")]
[Authorize(Policy = "EditorOrAdmin")]
public sealed class AdminPostsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<AdminPostSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(new GetAdminPostsQuery(page, pageSize), cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AdminPostDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] UpsertPostRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreatePostCommand(
            request.Slug ?? string.Empty,
            request.Title ?? string.Empty,
            request.Excerpt ?? string.Empty,
            request.Category ?? string.Empty,
            request.PublishedAt,
            request.ReadTimeMinutes,
            request.Author ?? string.Empty,
            request.Image ?? string.Empty,
            request.IsFeatured,
            request.IsPublished,
            request.Body ?? []);

        var response = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AdminPostDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpsertPostRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdatePostCommand(
            id,
            request.Slug ?? string.Empty,
            request.Title ?? string.Empty,
            request.Excerpt ?? string.Empty,
            request.Category ?? string.Empty,
            request.PublishedAt,
            request.ReadTimeMinutes,
            request.Author ?? string.Empty,
            request.Image ?? string.Empty,
            request.IsFeatured,
            request.IsPublished,
            request.Body ?? []);

        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await sender.Send(new DeletePostCommand(id), cancellationToken);
        return NoContent();
    }

    public sealed record UpsertPostRequest(
        string? Slug,
        string? Title,
        string? Excerpt,
        string? Category,
        DateOnly PublishedAt,
        int ReadTimeMinutes,
        string? Author,
        string? Image,
        bool IsFeatured,
        bool IsPublished,
        IReadOnlyList<PostBlockDto>? Body);
}
