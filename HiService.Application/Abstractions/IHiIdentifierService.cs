using HiService.Contracts.Identifiers;

namespace HiService.Application.Abstractions;

public interface IHiIdentifierService
{
    Task<IdentifierSearchResponse> SearchIhiAsync(IhiSearchRequest request, RequestContext context, CancellationToken cancellationToken);
    Task<IdentifierSearchResponse> SearchHpioAsync(HpioSearchRequest request, RequestContext context, CancellationToken cancellationToken);
    Task<IdentifierSearchResponse> SearchHpiiAsync(HpiiSearchRequest request, RequestContext context, CancellationToken cancellationToken);
}
