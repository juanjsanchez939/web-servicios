using FluentValidation;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Escribe tu email.")
            .Must(Email.IsValid)
            .WithMessage("Introduce un email válido.");

        RuleFor(x => x.Password)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Escribe tu contraseña.");
    }
}
