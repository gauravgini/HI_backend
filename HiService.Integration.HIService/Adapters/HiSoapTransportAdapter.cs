using System.Net.Http.Headers;
using HiService.Integration.HIService.Soap;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HiService.Integration.HIService.Adapters;

public sealed class HiSoapTransportAdapter : IHiSoapTransportAdapter
{
    private readonly HttpClient _httpClient;
    private readonly IXmlSchemaValidator _schemaValidator;
    private readonly HiServiceOptions _options;
    private readonly ILogger<HiSoapTransportAdapter> _logger;

    public HiSoapTransportAdapter(
        HttpClient httpClient,
        IXmlSchemaValidator schemaValidator,
        IOptions<HiServiceOptions> options,
        ILogger<HiSoapTransportAdapter> logger)
    {
        _httpClient = httpClient;
        _schemaValidator = schemaValidator;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<HiSoapTransportResult> SendAsync(HiSoapRequest request, CancellationToken cancellationToken)
    {
        _schemaValidator.Validate(request.Xml);

        using var message = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/soap+xml"));
        message.Content = new StringContent(request.Xml);
        message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse($"application/soap+xml; charset=utf-8; action=\"{request.Action}\"");

        using var response = await _httpClient.SendAsync(message, cancellationToken);
        var responseXml = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("HI Service returned HTTP {StatusCode} for SOAP action {SoapAction}", response.StatusCode, request.Action);
        }

        return new HiSoapTransportResult(response.StatusCode, response.IsSuccessStatusCode, responseXml);
    }
}
