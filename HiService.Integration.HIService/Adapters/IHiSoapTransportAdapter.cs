using HiService.Integration.HIService.Soap;

namespace HiService.Integration.HIService.Adapters;

public interface IHiSoapTransportAdapter
{
    Task<HiSoapTransportResult> SendAsync(HiSoapRequest request, CancellationToken cancellationToken);
}
