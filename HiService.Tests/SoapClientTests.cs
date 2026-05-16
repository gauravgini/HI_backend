using System.Net;
using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Integration.HIService;
using HiService.Integration.HIService.Adapters;
using HiService.Integration.HIService.Soap;
using HiService.Integration.HIService.Xml;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HiService.Tests;

public sealed class SoapClientTests
{
    [Fact]
    public async Task Soap_fault_is_mapped_to_failed_result()
    {
        const string fault = """
        <soap:Envelope xmlns:soap="http://www.w3.org/2003/05/soap-envelope">
          <soap:Body>
            <soap:Fault>
              <soap:Code><soap:Value>soap:Sender</soap:Value></soap:Code>
              <soap:Reason><soap:Text>Invalid HI search</soap:Text></soap:Reason>
            </soap:Fault>
          </soap:Body>
        </soap:Envelope>
        """;

        var client = CreateClient(fault, HttpStatusCode.OK);

        var result = await client.SearchIhiAsync(
            new IhiSearchRequest("Jane", "Citizen", new DateOnly(1980, 1, 1), "F", null, null),
            new RequestContext("user", "org", "corr", "127.0.0.1"),
            CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("soap:Sender", result.FaultCode);
        Assert.Equal("Invalid HI search", result.FaultReason);
    }

    [Fact]
    public void Envelope_factory_uses_namespaced_elements()
    {
        var options = Options.Create(new HiServiceOptions());
        var adapter = new HiSoapRequestAdapter(options);

        var request = adapter.CreateIhiSearch(
            new IhiSearchRequest("Jane", "Citizen", new DateOnly(1980, 1, 1), "F", null, null),
            new RequestContext("user", "org", "corr", "127.0.0.1"));

        Assert.Contains(HiXmlNamespaces.HiCommonV5.NamespaceName, request.Xml);
        Assert.Contains("searchIHI", request.Xml);
        Assert.Contains("xmlns:wsa=\"http://www.w3.org/2005/08/addressing\"", request.Xml);
    }

    [Fact]
    public void Response_adapter_reads_identifier_only_from_known_hi_namespaces()
    {
        var options = Options.Create(new HiServiceOptions());
        var adapter = new HiSoapResponseAdapter(new XmlSchemaValidator(options, NullLogger<XmlSchemaValidator>.Instance));
        var transportResult = new HiSoapTransportResult(HttpStatusCode.OK, true, $"""
        <soap:Envelope xmlns:soap="{HiXmlNamespaces.Soap12}" xmlns:hi="{HiXmlNamespaces.HiCommonV5}">
          <soap:Body>
            <hi:searchIHIResponse>
              <hi:ihi>8003601234567890</hi:ihi>
            </hi:searchIHIResponse>
          </soap:Body>
        </soap:Envelope>
        """);

        var result = adapter.ToIdentifierResult(new HiSoapRequest("urn:test", "<request />"), transportResult);

        Assert.True(result.Success);
        Assert.Equal("8003601234567890", result.Identifier);
    }

    private static HiSoapClient CreateClient(string responseXml, HttpStatusCode statusCode)
    {
        var options = Options.Create(new HiServiceOptions { BaseUrl = "https://example.test/soap" });
        var httpClient = new HttpClient(new StubHttpMessageHandler(responseXml, statusCode));
        var schemaValidator = new XmlSchemaValidator(options, NullLogger<XmlSchemaValidator>.Instance);
        var requestAdapter = new HiSoapRequestAdapter(options);
        var transportAdapter = new HiSoapTransportAdapter(
            httpClient,
            schemaValidator,
            options,
            NullLogger<HiSoapTransportAdapter>.Instance);
        var responseAdapter = new HiSoapResponseAdapter(schemaValidator);

        return new HiSoapClient(
            requestAdapter,
            transportAdapter,
            responseAdapter);
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly string _responseXml;
        private readonly HttpStatusCode _statusCode;

        public StubHttpMessageHandler(string responseXml, HttpStatusCode statusCode)
        {
            _responseXml = responseXml;
            _statusCode = statusCode;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_responseXml)
            });
    }
}
