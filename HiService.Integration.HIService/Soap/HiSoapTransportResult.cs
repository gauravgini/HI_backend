using System.Net;

namespace HiService.Integration.HIService.Soap;

public sealed record HiSoapTransportResult(HttpStatusCode StatusCode, bool IsSuccessStatusCode, string ResponseXml);
