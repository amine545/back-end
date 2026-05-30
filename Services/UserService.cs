using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> _users = new(
        new[]
        {
            new KeyValuePair<int, User>(1, new User
            {
                Id = 1,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@techhive.com",
                Department = "HR",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            }),
            new KeyValuePair<int, User>(2, new User
            {
                Id = 2,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@techhive.com",
                Department = "IT",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            })
        });

    private int _nextId = 3;

    public IEnumerable<User> GetAllUsers()
    {
        return _users.Values
            .OrderBy(u => u.Id)
            .Select(u => CloneUser(u))
            .ToList();
    }

    public User? GetUserById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return _users.TryGetValue(id, out var user) ? CloneUser(user) : null;
    }

    public User CreateUser(User user)
    {
        if (EmailExists(user.Email))
        {
            throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
        }

        var newUser = new User
        {
            Id = Interlocked.Increment(ref _nextId) - 1,
            FirstName = user.FirstName.Trim(),
            LastName = user.LastName.Trim(),
            Email = user.Email.Trim().ToLowerInvariant(),
            Department = user.Department?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        if (!_users.TryAdd(newUser.Id, newUser))
        {
            throw new InvalidOperationException("Unable to create user. Please try again.");
        }

        return CloneUser(newUser);
    }

    public User? UpdateUser(int id, User user)
    {
        if (id <= 0 || !_users.TryGetValue(id, out var existingUser))
        {
            return null;
        }

        var normalizedEmail = user.Email.Trim().ToLowerInvariant();
        if (EmailExists(normalizedEmail, excludeUserId: id))
        {
            throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
        }

        existingUser.FirstName = user.FirstName.Trim();
        existingUser.LastName = user.LastName.Trim();
        existingUser.Email = normalizedEmail;
        existingUser.Department = user.Department?.Trim() ?? string.Empty;

        return CloneUser(existingUser);
    }

    public bool DeleteUser(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        return _users.TryRemove(id, out _);
    }

    public bool EmailExists(string email, int? excludeUserId = null)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return _users.Values.Any(u =>
            u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            (!excludeUserId.HasValue || u.Id != excludeUserId.Value));
    }

    private static User CloneUser(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Department = user.Department,
        CreatedAt = user.CreatedAt
    };
}
