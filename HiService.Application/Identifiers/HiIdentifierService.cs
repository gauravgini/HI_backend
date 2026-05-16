using System.Text.Json;
using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Domain.Identifiers;
using Microsoft.Extensions.Logging;

namespace HiService.Application.Identifiers;

public sealed class HiIdentifierService : IHiIdentifierService
{
    private readonly IHiSoapClient _soapClient;
    private readonly IIdentifierRequestStore _store;
    private readonly ILogger<HiIdentifierService> _logger;

    public HiIdentifierService(IHiSoapClient soapClient, IIdentifierRequestStore store, ILogger<HiIdentifierService> logger)
    {
        _soapClient = soapClient;
        _store = store;
        _logger = logger;
    }

    public Task<IdentifierSearchResponse> SearchIhiAsync(IhiSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        ExecuteAsync(IdentifierType.Ihi, request, context, () => _soapClient.SearchIhiAsync(request, context, cancellationToken), cancellationToken);

    public Task<IdentifierSearchResponse> SearchHpioAsync(HpioSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        ExecuteAsync(IdentifierType.Hpio, request, context, () => _soapClient.SearchHpioAsync(request, context, cancellationToken), cancellationToken);

    public Task<IdentifierSearchResponse> SearchHpiiAsync(HpiiSearchRequest request, RequestContext context, CancellationToken cancellationToken) =>
        ExecuteAsync(IdentifierType.Hpii, request, context, () => _soapClient.SearchHpiiAsync(request, context, cancellationToken), cancellationToken);

    private async Task<IdentifierSearchResponse> ExecuteAsync<TRequest>(
        IdentifierType identifierType,
        TRequest request,
        RequestContext context,
        Func<Task<SoapIdentifierResult>> execute,
        CancellationToken cancellationToken)
    {
        var requestEntity = new IdentifierRequest(
            identifierType,
            JsonSerializer.Serialize(request),
            context.OrganisationId,
            context.UserId,
            context.CorrelationId,
            context.SourceIp);

        var result = await execute();
        var responseEntity = new IdentifierResponse(
            requestEntity.Id,
            result.Success,
            result.Identifier,
            result.RawResponseXml,
            result.FaultCode,
            result.FaultReason);

        await _store.SaveAsync(requestEntity, responseEntity, cancellationToken);

        _logger.LogInformation(
            "HI identifier search completed. Type={IdentifierType} Success={Success} CorrelationId={CorrelationId}",
            identifierType,
            result.Success,
            context.CorrelationId);

        return new IdentifierSearchResponse(
            result.Success,
            identifierType.ToString(),
            result.Identifier,
            context.CorrelationId,
            result.FaultCode,
            result.FaultReason);
    }
}
