namespace KeyTalk.Backend.Models;

/// <summary>
/// User domain model matching the proto definition.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<int> CertificateIds { get; set; } = new();
}

