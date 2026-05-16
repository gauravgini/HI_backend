namespace HiService.Integration.HIService;

public sealed class HiServiceOptions
{
    public const string SectionName = "HIService";

    public string BaseUrl { get; init; } = "https://localhost/hi-service";
    public string IhiAction { get; init; } = "urn:hi:ihi:search";
    public string HpioAction { get; init; } = "urn:hi:hpio:search";
    public string HpiiAction { get; init; } = "urn:hi:hpii:search";
    public string? SigningCertificatePath { get; init; }
    public string? SigningCertificatePassword { get; init; }
    public string? ClientCertificatePath { get; init; }
    public string? ClientCertificatePassword { get; init; }
    public string? SchemaPath { get; init; }
    public string ProductName { get; init; } = "HiService";
    public string ProductVersion { get; init; } = "1.0.0";
}
