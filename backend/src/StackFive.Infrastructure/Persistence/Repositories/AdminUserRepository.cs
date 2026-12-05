using Microsoft.EntityFrameworkCore;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using EmailValue = StackFive.Domain.ValueObjects.Email;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class AdminUserRepository(AppDbContext dbContext) : IAdminUserRepository
{
    public Task<AdminUser?> GetByEmailAsync(EmailValue email, CancellationToken cancellationToken = default) =>
        dbContext.AdminUsers.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
}
