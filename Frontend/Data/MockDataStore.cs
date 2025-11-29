using Contracts;

namespace KeyTalk.Data;

/// <summary>
/// In-memory data store with seeded users and certificates.
/// </summary>
public class MockDataStore
{
    private readonly List<User> _users;
    private readonly List<Certificate> _certificates;

    public MockDataStore()
    {
        _users = new List<User>();
        _certificates = new List<Certificate>();

        SeedData();
    }

    private void SeedData()
    {
        // Seed Users (at least 5)
        var user1 = new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com", CertificateIds = { 1, 2 } };
        var user2 = new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", CertificateIds = { 3, 4, 5 } };
        var user3 = new User { Id = 3, Name = "Bob Johnson", Email = "bob.johnson@example.com", CertificateIds = { 6, 7 } };
        var user4 = new User { Id = 4, Name = "Alice Williams", Email = "alice.williams@example.com", CertificateIds = { 8 } };
        var user5 = new User { Id = 5, Name = "Charlie Brown", Email = "charlie.brown@example.com", CertificateIds = { 9, 10, 11 } };

        _users.AddRange(new[] { user1, user2, user3, user4, user5 });

        // Seed Certificates (at least 10, linked to users)
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var oneYearFromNow = DateTimeOffset.UtcNow.AddYears(1).ToUnixTimeSeconds();
        var twoYearsFromNow = DateTimeOffset.UtcNow.AddYears(2).ToUnixTimeSeconds();

        _certificates.AddRange(new[]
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
        });
    }

    public IEnumerable<User> GetAllUsers()
    {
        return _users;
    }

    public IEnumerable<Certificate> GetCertificatesForUser(int userId)
    {
        return _certificates.Where(c => c.UserId == userId);
    }
}

