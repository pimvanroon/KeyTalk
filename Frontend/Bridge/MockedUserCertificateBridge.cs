using Contracts;
using KeyTalk.Data;

namespace KeyTalk.Bridge;

/// <summary>
/// Mocked bridge implementation that returns seeded in-memory data.
/// This IS the backend in mock mode - no real gRPC server is needed.
/// </summary>
public class MockedUserCertificateBridge : IUserCertificateBridge
{
    private readonly MockDataStore _dataStore;

    public MockedUserCertificateBridge()
    {
        _dataStore = new MockDataStore();
    }

    public Task<IEnumerable<User>> GetUsersAsync()
    {
        return Task.FromResult(_dataStore.GetAllUsers());
    }

    public Task<IEnumerable<Certificate>> GetCertificatesForUserAsync(int userId)
    {
        return Task.FromResult(_dataStore.GetCertificatesForUser(userId));
    }
}

