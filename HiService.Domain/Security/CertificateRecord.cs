using HiService.Domain.Common;

namespace HiService.Domain.Security;

public sealed class CertificateRecord : Entity
{
    private CertificateRecord() { }

    public CertificateRecord(string name, string thumbprint, DateTimeOffset expiresAt, string purpose)
    {
        Name = name;
        Thumbprint = thumbprint;
        ExpiresAt = expiresAt;
        Purpose = purpose;
    }

    public string Name { get; private set; } = string.Empty;
    public string Thumbprint { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public string Purpose { get; private set; } = string.Empty;
}
