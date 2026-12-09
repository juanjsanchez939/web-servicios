using Microsoft.Extensions.Logging.Abstractions;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Newsletter.Commands.SubscribeNewsletter;
using StackFive.Application.Features.Newsletter.Commands.UnsubscribeNewsletter;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;
using Xunit;

namespace StackFive.Application.Tests.Features.Newsletter;

public sealed class NewsletterTests
{
    private sealed class FakeNewsletterRepository : INewsletterRepository
    {
        public List<NewsletterSubscriber> Subscribers { get; } = [];

        public Task<NewsletterSubscriber?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
            Task.FromResult(Subscribers.FirstOrDefault(s => s.Email == email));

        public Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(string token, CancellationToken cancellationToken = default) =>
            Task.FromResult(Subscribers.FirstOrDefault(s => s.UnsubscribeToken == token));

        public Task AddAsync(NewsletterSubscriber subscriber, CancellationToken cancellationToken = default)
        {
            Subscribers.Add(subscriber);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<NewsletterSubscriber> Items, int TotalCount)> GetPagedAsync(
            bool? activeOnly,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<NewsletterSubscriber>, int)>((Subscribers, Subscribers.Count));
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

    [Theory]
    [InlineData("", "Escribe tu email.")]
    [InlineData("invalido", "Introduce un email válido.")]
    public void SubscribeValidator_WhenInvalid_ReturnsExpectedMessage(string email, string expectedMessage)
    {
        var validator = new SubscribeNewsletterCommandValidator();

        var result = validator.Validate(new SubscribeNewsletterCommand(email));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == expectedMessage);
    }

    [Fact]
    public async Task SubscribeHandler_CreatesNewAndHandlesDuplicateIdempotently()
    {
        var repo = new FakeNewsletterRepository();
        var uow = new FakeUnitOfWork();
        var handler = new SubscribeNewsletterCommandHandler(
            repo,
            uow,
            NullLogger<SubscribeNewsletterCommandHandler>.Instance);

        var first = await handler.Handle(new SubscribeNewsletterCommand("Dev@Empresa.com"), CancellationToken.None);
        var second = await handler.Handle(new SubscribeNewsletterCommand("  dev@empresa.com "), CancellationToken.None);

        Assert.True(first.Ok);
        Assert.False(first.AlreadySubscribed);
        Assert.Single(repo.Subscribers);
        Assert.Equal(1, uow.SaveCount);

        Assert.True(second.Ok);
        Assert.True(second.AlreadySubscribed);
        Assert.Equal(first.Id, second.Id);
        Assert.Single(repo.Subscribers);
        Assert.Equal(1, uow.SaveCount);
    }

    [Fact]
    public async Task SubscribeHandler_WhenPreviouslyUnsubscribed_ReactivatesSubscriber()
    {
        var repo = new FakeNewsletterRepository();
        var existing = NewsletterSubscriber.Create("dev@empresa.com");
        existing.Unsubscribe();
        repo.Subscribers.Add(existing);

        var uow = new FakeUnitOfWork();
        var handler = new SubscribeNewsletterCommandHandler(
            repo,
            uow,
            NullLogger<SubscribeNewsletterCommandHandler>.Instance);

        var response = await handler.Handle(new SubscribeNewsletterCommand("dev@empresa.com"), CancellationToken.None);

        Assert.True(response.Ok);
        Assert.False(response.AlreadySubscribed);
        Assert.True(existing.IsActive);
        Assert.Equal(1, uow.SaveCount);
    }

    [Fact]
    public async Task UnsubscribeHandler_WhenTokenExists_DeactivatesSubscriber()
    {
        var repo = new FakeNewsletterRepository();
        var subscriber = NewsletterSubscriber.Create("dev@empresa.com");
        repo.Subscribers.Add(subscriber);

        var uow = new FakeUnitOfWork();
        var handler = new UnsubscribeNewsletterCommandHandler(
            repo,
            uow,
            NullLogger<UnsubscribeNewsletterCommandHandler>.Instance);

        var response = await handler.Handle(
            new UnsubscribeNewsletterCommand(subscriber.UnsubscribeToken),
            CancellationToken.None);

        Assert.True(response.Ok);
        Assert.False(subscriber.IsActive);
        Assert.Equal(1, uow.SaveCount);
    }

    [Fact]
    public async Task UnsubscribeHandler_WhenTokenNotFound_ThrowsNotFoundException()
    {
        var handler = new UnsubscribeNewsletterCommandHandler(
            new FakeNewsletterRepository(),
            new FakeUnitOfWork(),
            NullLogger<UnsubscribeNewsletterCommandHandler>.Instance);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new UnsubscribeNewsletterCommand("token-inexistente"), CancellationToken.None));
    }
}
