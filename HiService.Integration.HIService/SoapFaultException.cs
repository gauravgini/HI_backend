namespace HiService.Integration.HIService;

public sealed class SoapFaultException : Exception
{
    public SoapFaultException(string? code, string? reason, string rawXml)
        : base(reason ?? "HI Service SOAP fault")
    {
        Code = code;
        RawXml = rawXml;
    }

    public string? Code { get; }
    public string RawXml { get; }
}
