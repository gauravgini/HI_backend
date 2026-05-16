using HiService.Contracts.Identifiers;

namespace HiService.Application.Abstractions;

public interface IHiSoapClient
{
    Task<SoapIdentifierResult> SearchIhiAsync(IhiSearchRequest request, RequestContext context, CancellationToken cancellationToken);
    Task<SoapIdentifierResult> SearchHpioAsync(HpioSearchRequest request, RequestContext context, CancellationToken cancellationToken);
    Task<SoapIdentifierResult> SearchHpiiAsync(HpiiSearchRequest request, RequestContext context, CancellationToken cancellationToken);
}

public sealed record SoapIdentifierResult(
    bool Success,
    string? Identifier,
    string RawRequestXml,
    string RawResponseXml,
    string? FaultCode,
    string? FaultReason);
