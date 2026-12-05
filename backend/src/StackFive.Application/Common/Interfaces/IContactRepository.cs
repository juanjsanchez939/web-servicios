using StackFive.Domain.Entities;

namespace StackFive.Application.Common.Interfaces;

public interface IContactRepository
{
    Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default);
}
