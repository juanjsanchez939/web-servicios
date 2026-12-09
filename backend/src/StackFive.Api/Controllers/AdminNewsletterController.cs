using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Newsletter.Dtos;
using StackFive.Application.Features.Newsletter.Queries.GetAdminSubscribers;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/admin/newsletter")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminNewsletterController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<AdminSubscriberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? activeOnly = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(
            new GetAdminSubscribersQuery(activeOnly, page, pageSize),
            cancellationToken);

        return Ok(response);
    }
}
