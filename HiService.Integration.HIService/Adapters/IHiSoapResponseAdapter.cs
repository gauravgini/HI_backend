using HiService.Application.Abstractions;
using HiService.Integration.HIService.Soap;

namespace HiService.Integration.HIService.Adapters;

public interface IHiSoapResponseAdapter
{
    SoapIdentifierResult ToIdentifierResult(HiSoapRequest request, HiSoapTransportResult transportResult);
}
