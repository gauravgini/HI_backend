using System.Net;
using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Integration.HIService;
using HiService.Integration.HIService.Adapters;
using HiService.Integration.HIService.Soap;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HiService.Tests.Conformance;

public sealed class HiServiceConformanceV501Tests
{
    public static IEnumerable<object[]> Scenarios() =>
        ConformanceScenarioLoader.LoadAll().Select(scenario => new object[] { scenario });

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void Rest_request_fixture_can_be_mapped_to_namespace_safe_soap_envelope(ConformanceScenario scenario)
    {
        var adapter = new HiSoapRequestAdapter(Options.Create(new HiServiceOptions()));
        var context = new RequestContext("conformance-user", "8003620000000000", scenario.Id, "127.0.0.1");

        var request = CreateSoapRequest(adapter, scenario, ConformanceTestData.LoadRequest(scenario), context);

        Assert.Equal(ExpectedAction(scenario.IdentifierType), request.Action);
        Assert.Contains("http://www.w3.org/2003/05/soap-envelope", request.Xml);
        Assert.Contains("http://ns.electronichealth.net.au/hi/xsd/common/5.0", request.Xml);
        Assert.Contains(scenario.Id, request.Xml);
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void Soapui_mock_response_can_be_parsed_into_expected_conformance_outcome(ConformanceScenario scenario)
    {
        var options = Options.Create(new HiServiceOptions());
        var responseAdapter = new HiSoapResponseAdapter(new XmlSchemaValidator(options, NullLogger<XmlSchemaValidator>.Instance));
        var soapRequest = new HiSoapRequest(ExpectedAction(scenario.IdentifierType), "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\" />");
        var transport = new HiSoapTransportResult(HttpStatusCode.OK, true, ConformanceTestData.LoadMockResponse(scenario));

        var result = responseAdapter.ToIdentifierResult(soapRequest, transport);

        Assert.Equal(scenario.ExpectsSuccess, result.Success);
        Assert.Equal(scenario.ExpectedIdentifier, result.Identifier);
        Assert.Equal(scenario.ExpectedFaultCode, result.FaultCode);
    }

    private static HiSoapRequest CreateSoapRequest(
        IHiSoapRequestAdapter adapter,
        ConformanceScenario scenario,
        object request,
        RequestContext context) =>
        request switch
        {
            IhiSearchRequest ihi => adapter.CreateIhiSearch(ihi, context),
            HpioSearchRequest hpio => adapter.CreateHpioSearch(hpio, context),
            HpiiSearchRequest hpii => adapter.CreateHpiiSearch(hpii, context),
            _ => throw new NotSupportedException($"Unsupported request fixture for {scenario.Id}.")
        };

    private static string ExpectedAction(string identifierType) =>
        identifierType.ToUpperInvariant() switch
        {
            "IHI" => "urn:hi:ihi:search",
            "HPIO" => "urn:hi:hpio:search",
            "HPII" => "urn:hi:hpii:search",
            _ => throw new NotSupportedException($"Unsupported identifier type {identifierType}.")
        };
}
