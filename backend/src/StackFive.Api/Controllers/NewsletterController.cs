using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;
using StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;

namespace StackFive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class NewsletterController(ISender sender) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("newsletter")]
    [ProducesResponseType(typeof(SubscribeNewsletterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(SubscribeNewsletterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Subscribe(
        [FromBody] SubscribeNewsletterRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SubscribeNewsletterCommand(request.Email ?? string.Empty);
        var response = await sender.Send(command, cancellationToken);

        var statusCode = response.AlreadySubscribed
            ? StatusCodes.Status200OK
            : StatusCodes.Status201Created;

        return StatusCode(statusCode, response);
    }

    [HttpPost("unsubscribe")]
    [EnableRateLimiting("newsletter")]
    [ProducesResponseType(typeof(UnsubscribeNewsletterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Unsubscribe(
        [FromBody] UnsubscribeNewsletterRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UnsubscribeNewsletterCommand(request.Token ?? string.Empty);
        var response = await sender.Send(command, cancellationToken);

        return Ok(response);
    }

    public sealed record SubscribeNewsletterRequest(string? Email);

    public sealed record UnsubscribeNewsletterRequest(string? Token);
}
