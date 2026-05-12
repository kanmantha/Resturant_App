using System.Collections.Concurrent;

namespace Dominos.Web.Services;

public class UserRecord
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class UserStore
{
    private readonly ConcurrentDictionary<string, UserRecord> _users = new();

    public UserStore()
    {
        _users["admin"] = new UserRecord
        {
            FullName = "Administrator",
            Username = "admin",
            Password = "admin123",
            Email = "admin@dominos.com"
        };
    }

    public bool TryRegister(UserRecord user)
    {
        return _users.TryAdd(user.Username.ToLowerInvariant(), user);
    }

    public UserRecord? Validate(string username, string password)
    {
        if (_users.TryGetValue(username.ToLowerInvariant(), out var user))
        {
            if (user.Password == password)
                return user;
        }
        return null;
    }

    public bool UsernameExists(string username)
    {
        return _users.ContainsKey(username.ToLowerInvariant());
    }
}
