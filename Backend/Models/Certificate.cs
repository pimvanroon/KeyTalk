namespace KeyTalk.Backend.Models;

/// <summary>
/// Certificate domain model matching the proto definition.
/// </summary>
public class Certificate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public long ValidFrom { get; set; } // Unix timestamp
    public long ValidTo { get; set; }   // Unix timestamp
    public int UserId { get; set; }      // Owner user ID
}

