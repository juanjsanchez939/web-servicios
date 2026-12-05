using StackFive.Domain.Entities;
using StackFive.Domain.Enums;

namespace StackFive.Application.Common.Interfaces;

public interface IContactRepository
{
    Task AddAsync(ContactMessage message, CancellationToken cancellationToken = default);
    Task<ContactMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(
        ContactStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
