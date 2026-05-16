using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Integration.HIService.Soap;

namespace HiService.Integration.HIService.Adapters;

public interface IHiSoapRequestAdapter
{
    HiSoapRequest CreateIhiSearch(IhiSearchRequest request, RequestContext context);
    HiSoapRequest CreateHpioSearch(HpioSearchRequest request, RequestContext context);
    HiSoapRequest CreateHpiiSearch(HpiiSearchRequest request, RequestContext context);
}
