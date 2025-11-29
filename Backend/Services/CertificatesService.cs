using Grpc.Core;
using KeyTalk.Backend.Repositories;
using Contracts;

namespace KeyTalk.Backend.Services;

/// <summary>
/// gRPC service implementation for Certificates.
/// </summary>
public class CertificatesService : Contracts.CertificatesService.CertificatesServiceBase
{
    private readonly ICertificateRepository _certificateRepository;
    private readonly ILogger<CertificatesService> _logger;

    public CertificatesService(ICertificateRepository certificateRepository, ILogger<CertificatesService> logger)
    {
        _certificateRepository = certificateRepository;
        _logger = logger;
    }

    public override async Task<GetCertificatesResponse> GetCertificates(GetCertificatesRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetCertificates called for user ID: {UserId}", request.UserId);

        try
        {
            IEnumerable<KeyTalk.Backend.Models.Certificate> certificates;

            if (request.UserId > 0)
            {
                certificates = await _certificateRepository.GetCertificatesByUserIdAsync(request.UserId);
            }
            else
            {
                // If no user ID specified, return all certificates
                certificates = await _certificateRepository.GetAllCertificatesAsync();
            }

            var response = new GetCertificatesResponse();
            foreach (var certificate in certificates)
            {
                response.Certificates.Add(new Certificate
                {
                    Id = certificate.Id,
                    Name = certificate.Name,
                    Issuer = certificate.Issuer,
                    SerialNumber = certificate.SerialNumber,
                    ValidFrom = certificate.ValidFrom,
                    ValidTo = certificate.ValidTo,
                    UserId = certificate.UserId
                });
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting certificates for user {UserId}", request.UserId);
            throw new RpcException(new Status(StatusCode.Internal, "An error occurred while retrieving certificates."));
        }
    }

    public override async Task<GetCertificateResponse> GetCertificate(GetCertificateRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetCertificate called for certificate ID: {CertificateId}", request.CertificateId);

        try
        {
            if (request.CertificateId <= 0)
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Certificate ID must be greater than 0."));
            }

            var certificate = await _certificateRepository.GetCertificateByIdAsync(request.CertificateId);
            
            if (certificate == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Certificate with ID {request.CertificateId} not found."));
            }

            var response = new GetCertificateResponse
            {
                Certificate = new Certificate
                {
                    Id = certificate.Id,
                    Name = certificate.Name,
                    Issuer = certificate.Issuer,
                    SerialNumber = certificate.SerialNumber,
                    ValidFrom = certificate.ValidFrom,
                    ValidTo = certificate.ValidTo,
                    UserId = certificate.UserId
                }
            };

            return response;
        }
        catch (RpcException)
        {
            throw; // Re-throw RPC exceptions
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting certificate {CertificateId}", request.CertificateId);
            throw new RpcException(new Status(StatusCode.Internal, "An error occurred while retrieving the certificate."));
        }
    }
}

