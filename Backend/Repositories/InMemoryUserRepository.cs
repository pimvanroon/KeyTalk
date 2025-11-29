using KeyTalk.Backend.Models;

namespace KeyTalk.Backend.Repositories;

/// <summary>
/// In-memory implementation of IUserRepository with seeded data.
/// </summary>
public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users;

    public InMemoryUserRepository()
    {
        _users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", CertificateIds = new List<int> { 1, 2 } },
            new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", CertificateIds = new List<int> { 3, 4, 5 } },
            new User { Id = 3, Name = "Bob Johnson", Email = "bob.johnson@example.com", CertificateIds = new List<int> { 6, 7 } },
            new User { Id = 4, Name = "Alice Williams", Email = "alice.williams@example.com", CertificateIds = new List<int> { 8 } },
            new User { Id = 5, Name = "Charlie Brown", Email = "charlie.brown@example.com", CertificateIds = new List<int> { 9, 10, 11 } }
        };
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_users);
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        return Task.FromResult(user);
    }
}

