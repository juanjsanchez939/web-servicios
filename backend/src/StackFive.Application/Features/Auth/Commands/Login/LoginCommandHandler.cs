using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IAdminUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        user.RecordLogin();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = jwtTokenGenerator.Generate(user);

        return new LoginResponse(
            token.AccessToken,
            token.ExpiresAtUtc,
            user.Email.Value,
            user.Name,
            user.Role.ToString());
    }
}
