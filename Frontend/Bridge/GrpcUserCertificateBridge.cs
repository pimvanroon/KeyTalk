using Contracts;
using KeyTalk.Services;

namespace KeyTalk.Bridge;

/// <summary>
/// Real gRPC bridge that calls actual gRPC services.
/// </summary>
public class GrpcUserCertificateBridge : IUserCertificateBridge
{
    private readonly UserServiceClientWrapper _userClient;
    private readonly CertificateServiceClientWrapper _certificateClient;

    public GrpcUserCertificateBridge(
        UserServiceClientWrapper userClient,
        CertificateServiceClientWrapper certificateClient)
    {
        _userClient = userClient;
        _certificateClient = certificateClient;
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        try
        {
            var response = await _userClient.GetUsersAsync();
            return response.Users;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to get users from gRPC backend", ex);
        }
    }

    public async Task<IEnumerable<Certificate>> GetCertificatesForUserAsync(int userId)
    {
        try
        {
            var response = await _certificateClient.GetCertificatesAsync(userId);
            return response.Certificates;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to get certificates for user {userId} from gRPC backend", ex);
        }
    }
}

