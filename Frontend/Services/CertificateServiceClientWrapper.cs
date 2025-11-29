using Contracts;
using Grpc.Net.Client;

namespace KeyTalk.Services;

/// <summary>
/// Wrapper for the generated CertificatesService client.
/// In mock mode, this is not used, but it's available for future gRPC implementation.
/// </summary>
public class CertificateServiceClientWrapper
{
    private readonly CertificatesService.CertificatesServiceClient _client;

    public CertificateServiceClientWrapper(GrpcChannel channel)
    {
        _client = new CertificatesService.CertificatesServiceClient(channel);
    }

    public async Task<GetCertificatesResponse> GetCertificatesAsync(int userId)
    {
        var request = new GetCertificatesRequest { UserId = userId };
        return await _client.GetCertificatesAsync(request);
    }
}

