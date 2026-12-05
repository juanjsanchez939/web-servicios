using MediatR;

namespace StackFive.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string Email,
    string Name,
    string Role);
