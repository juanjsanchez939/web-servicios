using FluentValidation;
using MediatR;
using StackFive.Application.Common.Behaviors;
using Xunit;

namespace StackFive.Application.Tests.Behaviors;

public sealed class ValidationBehaviorTests
{
    private sealed record PingCommand(string Message) : IRequest<string>;

    private sealed class PingCommandValidator : AbstractValidator<PingCommand>
    {
        public PingCommandValidator()
        {
            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("El mensaje es obligatorio.")
                .MinimumLength(3).WithMessage("Mínimo 3 caracteres.");
        }
    }

    [Fact]
    public async Task Handle_WhenRequestIsInvalid_ThrowsValidationException_AndSkipsHandler()
    {
        var behavior = new ValidationBehavior<PingCommand, string>([new PingCommandValidator()]);
        var handlerCalled = false;

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(
                new PingCommand("a"),
                () =>
                {
                    handlerCalled = true;
                    return Task.FromResult("pong");
                },
                CancellationToken.None));

        Assert.False(handlerCalled);
        Assert.Contains(exception.Errors, e => e.PropertyName == nameof(PingCommand.Message));
    }

    [Fact]
    public async Task Handle_WhenRequestIsValid_InvokesNextDelegate()
    {
        var behavior = new ValidationBehavior<PingCommand, string>([new PingCommandValidator()]);

        var result = await behavior.Handle(
            new PingCommand("hola"),
            () => Task.FromResult("pong"),
            CancellationToken.None);

        Assert.Equal("pong", result);
    }
}
