using Grpc.Core;
using KeyTalk.Backend.Repositories;
using Contracts;

namespace KeyTalk.Backend.Services;

/// <summary>
/// gRPC service implementation for Users.
/// </summary>
public class UsersService : Contracts.UsersService.UsersServiceBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UsersService> _logger;

    public UsersService(IUserRepository userRepository, ILogger<UsersService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public override async Task<GetUsersResponse> GetUsers(GetUsersRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetUsers called");

        try
        {
            var users = await _userRepository.GetAllUsersAsync();
            
            var response = new GetUsersResponse();
            foreach (var user in users)
            {
                response.Users.Add(new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                });
                // Add certificate IDs
                response.Users[response.Users.Count - 1].CertificateIds.AddRange(user.CertificateIds);
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            throw new RpcException(new Status(StatusCode.Internal, "An error occurred while retrieving users."));
        }
    }

    public override async Task<GetUserResponse> GetUser(GetUserRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetUser called for user ID: {UserId}", request.UserId);

        try
        {
            if (request.UserId <= 0)
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "User ID must be greater than 0."));
            }

            var user = await _userRepository.GetUserByIdAsync(request.UserId);
            
            if (user == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"User with ID {request.UserId} not found."));
            }

            var response = new GetUserResponse
            {
                User = new User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                }
            };
            response.User.CertificateIds.AddRange(user.CertificateIds);

            return response;
        }
        catch (RpcException)
        {
            throw; // Re-throw RPC exceptions
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", request.UserId);
            throw new RpcException(new Status(StatusCode.Internal, "An error occurred while retrieving the user."));
        }
    }
}

