using FluentValidation;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;

public sealed class SubscribeNewsletterCommandValidator : AbstractValidator<SubscribeNewsletterCommand>
{
    public SubscribeNewsletterCommandValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Escribe tu email.")
            .Must(Email.IsValid)
            .WithMessage("Introduce un email válido.");
    }
}
