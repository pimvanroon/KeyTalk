using KeyTalk.Backend.Models;

namespace KeyTalk.Backend.Repositories;

/// <summary>
/// Repository interface for User data access.
/// </summary>
public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int userId);
}

