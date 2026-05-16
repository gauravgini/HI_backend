using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Integration.HIService.Adapters;

namespace HiService.Integration.HIService;

public sealed class HiSoapClient : IHiSoapClient
{
    private readonly IHiSoapRequestAdapter _requestAdapter;
    private readonly IHiSoapTransportAdapter _transportAdapter;
    private readonly IHiSoapResponseAdapter _responseAdapter;

    public HiSoapClient(
        IHiSoapRequestAdapter requestAdapter,
        IHiSoapTransportAdapter transportAdapter,
        IHiSoapResponseAdapter responseAdapter)
    {
        _requestAdapter = requestAdapter;
        _transportAdapter = transportAdapter;
        _responseAdapter = responseAdapter;
    }

    public Task<SoapIdentifierResult> SearchIhiAsync(IhiSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        SendAsync(_requestAdapter.CreateIhiSearch(request, context), cancellationToken);

    public Task<SoapIdentifierResult> SearchHpioAsync(HpioSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        SendAsync(_requestAdapter.CreateHpioSearch(request, context), cancellationToken);

    public Task<SoapIdentifierResult> SearchHpiiAsync(HpiiSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        SendAsync(_requestAdapter.CreateHpiiSearch(request, context), cancellationToken);

    private async Task<SoapIdentifierResult> SendAsync(Soap.HiSoapRequest request, CancellationToken cancellationToken)
    {
        var transportResult = await _transportAdapter.SendAsync(request, cancellationToken);
        return _responseAdapter.ToIdentifierResult(request, transportResult);
    }
}
