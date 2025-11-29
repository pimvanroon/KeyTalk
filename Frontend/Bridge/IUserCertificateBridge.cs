using Contracts;

namespace KeyTalk.Bridge;

/// <summary>
/// Bridge interface for accessing user and certificate data.
/// This is the main data entry point for the UI layer.
/// </summary>
public interface IUserCertificateBridge
{
    /// <summary>
    /// Gets all users.
    /// </summary>
    Task<IEnumerable<User>> GetUsersAsync();

    /// <summary>
    /// Gets certificates for a specific user.
    /// </summary>
    Task<IEnumerable<Certificate>> GetCertificatesForUserAsync(int userId);
}

