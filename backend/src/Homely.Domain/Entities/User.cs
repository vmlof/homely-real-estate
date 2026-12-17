using Homely.Domain.Abstractions;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class User : Entity<int>
{
    private User()
    {
    }

    private User(string email, string passwordHash, Role role)
    {
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Role Role { get; private set; }


    public static Result<User> Create(string email, string passwordHash, Role role)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result<User>.Failure(UserErrors.EmptyEmail);

        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result<User>.Failure(UserErrors.EmptyPassword);

        if (!Enum.IsDefined(role))
            return Result<User>.Failure(UserErrors.InvalidRole);

        var user = new User(email, passwordHash, role);
        return Result<User>.Success(user);
    }

    public Result ChangeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure(UserErrors.EmptyEmail);

        Email = email.Trim().ToLowerInvariant();
        return Result.Success();
    }

    public Result ChangePassword(string? currentPassword, string newPassword, IPasswordHasher passwordHasher)
    {
        if (string.IsNullOrEmpty(currentPassword) ||
            string.IsNullOrEmpty(PasswordHash) ||
            !passwordHasher.Verify(currentPassword, PasswordHash))
            return Result.Failure(SettingsErrors.InvalidCurrentPassword);

        if (string.IsNullOrWhiteSpace(newPassword))
            return Result.Failure(UserErrors.EmptyPassword);

        if (passwordHasher.Verify(newPassword, PasswordHash))
            return Result.Failure(SettingsErrors.SamePassword);

        var passwordHash = passwordHasher.Hash(newPassword);
        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result.Failure(UserErrors.EmptyPassword);

        PasswordHash = passwordHash;
        return Result.Success();
    }
}
