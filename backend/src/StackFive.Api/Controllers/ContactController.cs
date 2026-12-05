using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Contact.Commands.SubmitContact;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContactController(ISender sender) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("contact")]
    [ProducesResponseType(typeof(SubmitContactResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Submit(
        [FromBody] SubmitContactRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SubmitContactCommand(
            Name: request.Name ?? string.Empty,
            Email: request.Email ?? string.Empty,
            Company: request.Company,
            Service: request.Service ?? string.Empty,
            Message: request.Message ?? string.Empty,
            Consent: request.Consent);

        var response = await sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    public sealed record SubmitContactRequest(
        string? Name,
        string? Email,
        string? Company,
        string? Service,
        string? Message,
        bool Consent);
}
