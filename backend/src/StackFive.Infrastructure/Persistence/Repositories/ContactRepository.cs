using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class ContactRepository(AppDbContext dbContext) : IContactRepository
{
    public async Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default)
    {
        await dbContext.ContactMessages.AddAsync(message, cancellationToken);
    }
}
