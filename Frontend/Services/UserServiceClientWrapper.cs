using Contracts;
using Grpc.Net.Client;

namespace KeyTalk.Services;

/// <summary>
/// Wrapper for the generated UsersService client.
/// In mock mode, this is not used, but it's available for future gRPC implementation.
/// </summary>
public class UserServiceClientWrapper
{
    private readonly UsersService.UsersServiceClient _client;

    public UserServiceClientWrapper(GrpcChannel channel)
    {
        _client = new UsersService.UsersServiceClient(channel);
    }

    public async Task<GetUsersResponse> GetUsersAsync()
    {
        var request = new GetUsersRequest();
        return await _client.GetUsersAsync(request);
    }
}

