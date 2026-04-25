using InventoryApp.Domain.Common;
using System.Text.RegularExpressions;

namespace InventoryApp.Domain.Entities;

public sealed class User
{
    private User() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public static Result<User> Create(string name, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<User>.Failure("Name is required.");

        if (name.Length > 100)
            return Result<User>.Failure("Name must not exceed 100 characters.");

        if (string.IsNullOrWhiteSpace(email))
            return Result<User>.Failure("Email is required.");

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return Result<User>.Failure("Email is not valid.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            return Result<User>.Failure("Password hash is required.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        return Result<User>.Success(user);
    }

    public static User Reconstitute(Guid id, string name, string email, string passwordHash, DateTime createdAt)
    {
        return new User
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = createdAt
        };
    }
}
