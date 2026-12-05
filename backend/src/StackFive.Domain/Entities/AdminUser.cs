using StackFive.Domain.Common;
using StackFive.Domain.Enums;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class AdminUser : Entity
{
    public const int MaxNameLength = 120;
    public const int MaxPasswordHashLength = 256;

    public Email Email { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime? LastLoginAtUtc { get; private set; }

    private AdminUser()
    {
    }

    public static AdminUser Create(
        string email,
        string name,
        string passwordHash,
        UserRole role,
        bool isActive = true)
    {
        var emailVo = Email.Create(email);

        var trimmedName = name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedName) || trimmedName.Length > MaxNameLength)
        {
            throw new DomainException($"El nombre del usuario es obligatorio (máximo {MaxNameLength} caracteres).");
        }

        if (string.IsNullOrWhiteSpace(passwordHash) || passwordHash.Length > MaxPasswordHashLength)
        {
            throw new DomainException("El hash de contraseña no es válido.");
        }

        return new AdminUser
        {
            Email = emailVo,
            Name = trimmedName,
            PasswordHash = passwordHash,
            Role = role,
            IsActive = isActive,
        };
    }

    public void RecordLogin()
    {
        LastLoginAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        Touch();
    }
}
