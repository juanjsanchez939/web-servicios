using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Contact.Commands.UpdateContactStatus;
using StackFive.Application.Features.Contact.Dtos;
using StackFive.Application.Features.Contact.Queries.GetAdminContacts;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/admin/contacts")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminContactsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<AdminContactDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(new GetAdminContactsQuery(status, page, pageSize), cancellationToken);
        return Ok(response);
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(AdminContactDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateContactStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(
            new UpdateContactStatusCommand(id, request.Status ?? string.Empty),
            cancellationToken);

        return Ok(response);
    }

    public sealed record UpdateContactStatusRequest(string? Status);
}
