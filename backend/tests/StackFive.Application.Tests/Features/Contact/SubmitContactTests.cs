using Microsoft.Extensions.Logging.Abstractions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Contact.Commands.SubmitContact;
using StackFive.Domain.Entities;
using Xunit;

namespace StackFive.Application.Tests.Features.Contact;

public sealed class SubmitContactTests
{
    private sealed class FakeContactRepository : IContactRepository
    {
        public List<ContactMessage> Saved { get; } = [];

        public Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default)
        {
            Saved.Add(message);
            return Task.CompletedTask;
        }

        public Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Saved.FirstOrDefault(c => c.Id == id));

        public Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(
            StackFive.Domain.Enums.ContactStatus? status,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<ContactMessage>, int)>((Saved, Saved.Count));
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeEmailService(bool shouldThrow = false) : IEmailService
    {
        public List<ContactNotificationEmail> Sent { get; } = [];

        public Task SendContactNotificationAsync(
            ContactNotificationEmail notification,
            CancellationToken cancellationToken = default)
        {
            if (shouldThrow)
            {
                throw new InvalidOperationException("SMTP caído temporalmente");
            }

            Sent.Add(notification);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void Validator_WhenAllFieldsInvalid_ReturnsExpectedSpanishMessages()
    {
        var validator = new SubmitContactCommandValidator();
        var command = new SubmitContactCommand(
            Name: " ",
            Email: "invalido",
            Company: null,
            Service: "desconocido",
            Message: "corto",
            Consent: false);

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SubmitContactCommand.Name) && e.ErrorMessage == "Escribe tu nombre.");
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SubmitContactCommand.Email) && e.ErrorMessage == "Introduce un email válido.");
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SubmitContactCommand.Service) && e.ErrorMessage == "Elige un servicio válido.");
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SubmitContactCommand.Message) && e.ErrorMessage.Contains("mínimo 20", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SubmitContactCommand.Consent) && e.ErrorMessage == "Necesitamos tu consentimiento para responderte.");
    }

    [Fact]
    public async Task Handler_WhenValid_PersistsContactAndSendsEmail()
    {
        var repo = new FakeContactRepository();
        var uow = new FakeUnitOfWork();
        var email = new FakeEmailService();
        var handler = new SubmitContactCommandHandler(
            repo,
            uow,
            email,
            NullLogger<SubmitContactCommandHandler>.Instance);

        var command = new SubmitContactCommand(
            Name: "Carlos Méndez",
            Email: "Carlos@Acme.io",
            Company: "Acme",
            Service: "devops",
            Message: "Necesitamos containerizar nuestros servicios y armar CI/CD.",
            Consent: true);

        var response = await handler.Handle(command, CancellationToken.None);

        Assert.True(response.Ok);
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Single(repo.Saved);
        Assert.Equal(1, uow.SaveCount);
        Assert.Single(email.Sent);
        Assert.Equal("carlos@acme.io", email.Sent[0].Email);
    }

    [Fact]
    public async Task Handler_WhenEmailFails_StillReturnsSuccessAfterPersistingLead()
    {
        var repo = new FakeContactRepository();
        var uow = new FakeUnitOfWork();
        var failingEmail = new FakeEmailService(shouldThrow: true);
        var handler = new SubmitContactCommandHandler(
            repo,
            uow,
            failingEmail,
            NullLogger<SubmitContactCommandHandler>.Instance);

        var command = new SubmitContactCommand(
            Name: "Carlos Méndez",
            Email: "carlos@acme.io",
            Company: null,
            Service: "backend",
            Message: "Necesitamos migrar una API legacy hacia .NET 10.",
            Consent: true);

        var response = await handler.Handle(command, CancellationToken.None);

        Assert.True(response.Ok);
        Assert.Single(repo.Saved);
        Assert.Equal(1, uow.SaveCount);
    }
}
