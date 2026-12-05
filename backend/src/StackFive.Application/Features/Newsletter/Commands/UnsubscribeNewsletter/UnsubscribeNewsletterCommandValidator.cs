using FluentValidation;

namespace StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;

public sealed class UnsubscribeNewsletterCommandValidator : AbstractValidator<UnsubscribeNewsletterCommand>
{
    public UnsubscribeNewsletterCommandValidator()
    {
        RuleFor(x => x.Token)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El enlace de baja no es válido.");
    }
}
