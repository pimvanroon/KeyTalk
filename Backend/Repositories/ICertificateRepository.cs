using KeyTalk.Backend.Models;

namespace KeyTalk.Backend.Repositories;

/// <summary>
/// Repository interface for Certificate data access.
/// </summary>
public interface ICertificateRepository
{
    Task<IEnumerable<Certificate>> GetCertificatesByUserIdAsync(int userId);
    Task<Certificate?> GetCertificateByIdAsync(int certificateId);
    Task<IEnumerable<Certificate>> GetAllCertificatesAsync();
}

