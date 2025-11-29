using KeyTalk.Backend.Models;

namespace KeyTalk.Backend.Repositories;

/// <summary>
/// In-memory implementation of ICertificateRepository with seeded data.
/// </summary>
public class InMemoryCertificateRepository : ICertificateRepository
{
    private readonly List<Certificate> _certificates;

    public InMemoryCertificateRepository()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var oneYearFromNow = DateTimeOffset.UtcNow.AddYears(1).ToUnixTimeSeconds();
        var twoYearsFromNow = DateTimeOffset.UtcNow.AddYears(2).ToUnixTimeSeconds();

        _certificates = new List<Certificate>
        {
            new Certificate { Id = 1, Name = "SSL Certificate", Issuer = "Let's Encrypt", SerialNumber = "SN-001", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 1 },
            new Certificate { Id = 2, Name = "Code Signing Certificate", Issuer = "DigiCert", SerialNumber = "SN-002", ValidFrom = now, ValidTo = twoYearsFromNow, UserId = 1 },
            new Certificate { Id = 3, Name = "Client Certificate", Issuer = "GlobalSign", SerialNumber = "SN-003", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 2 },
            new Certificate { Id = 4, Name = "Server Certificate", Issuer = "Comodo", SerialNumber = "SN-004", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 2 },
            new Certificate { Id = 5, Name = "Email Certificate", Issuer = "Sectigo", SerialNumber = "SN-005", ValidFrom = now, ValidTo = twoYearsFromNow, UserId = 2 },
            new Certificate { Id = 6, Name = "Wildcard Certificate", Issuer = "Let's Encrypt", SerialNumber = "SN-006", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 3 },
            new Certificate { Id = 7, Name = "EV Certificate", Issuer = "DigiCert", SerialNumber = "SN-007", ValidFrom = now, ValidTo = twoYearsFromNow, UserId = 3 },
            new Certificate { Id = 8, Name = "Domain Certificate", Issuer = "GlobalSign", SerialNumber = "SN-008", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 4 },
            new Certificate { Id = 9, Name = "Multi-Domain Certificate", Issuer = "Comodo", SerialNumber = "SN-009", ValidFrom = now, ValidTo = oneYearFromNow, UserId = 5 },
            new Certificate { Id = 10, Name = "SAN Certificate", Issuer = "Sectigo", SerialNumber = "SN-010", ValidFrom = now, ValidTo = twoYearsFromNow, UserId = 5 },
            new Certificate { Id = 11, Name = "Extended Validation", Issuer = "DigiCert", SerialNumber = "SN-011", ValidFrom = now, ValidTo = twoYearsFromNow, UserId = 5 }
        };
    }

    public Task<IEnumerable<Certificate>> GetCertificatesByUserIdAsync(int userId)
    {
        var certificates = _certificates.Where(c => c.UserId == userId);
        return Task.FromResult(certificates);
    }

    public Task<Certificate?> GetCertificateByIdAsync(int certificateId)
    {
        var certificate = _certificates.FirstOrDefault(c => c.Id == certificateId);
        return Task.FromResult(certificate);
    }

    public Task<IEnumerable<Certificate>> GetAllCertificatesAsync()
    {
        return Task.FromResult<IEnumerable<Certificate>>(_certificates);
    }
}

