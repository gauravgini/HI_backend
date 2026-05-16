using System.Xml;
using System.Xml.Linq;
using HiService.Application.Abstractions;
using HiService.Integration.HIService.Soap;
using HiService.Integration.HIService.Xml;

namespace HiService.Integration.HIService.Adapters;

public sealed class HiSoapResponseAdapter : IHiSoapResponseAdapter
{
    private readonly IXmlSchemaValidator _schemaValidator;

    public HiSoapResponseAdapter(IXmlSchemaValidator schemaValidator)
    {
        _schemaValidator = schemaValidator;
    }

    public SoapIdentifierResult ToIdentifierResult(HiSoapRequest request, HiSoapTransportResult transportResult)
    {
        if (string.IsNullOrWhiteSpace(transportResult.ResponseXml))
        {
            return new SoapIdentifierResult(false, null, request.Xml, string.Empty, "EmptyResponse", "HI Service returned an empty SOAP response.");
        }

        var document = LoadDocument(transportResult.ResponseXml);
        var fault = TryReadFault(document);
        if (fault is not null)
        {
            return new SoapIdentifierResult(false, null, request.Xml, transportResult.ResponseXml, fault.Value.Code, fault.Value.Reason);
        }

        _schemaValidator.Validate(transportResult.ResponseXml);

        return new SoapIdentifierResult(
            transportResult.IsSuccessStatusCode,
            TryReadIdentifier(document),
            request.Xml,
            transportResult.ResponseXml,
            null,
            null);
    }

    private static XDocument LoadDocument(string xml)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader, settings);
        return XDocument.Load(reader, LoadOptions.None);
    }

    private static string? TryReadIdentifier(XContainer document) =>
        document.DescendantsInHiSchemas("ihi", "hpio", "hpii", "identifier")
            .FirstOrDefault()
            ?.Value;

    private static (string? Code, string? Reason)? TryReadFault(XContainer document)
    {
        var fault = document.Descendants().FirstOrDefault(element => HiXmlNamespaces.IsSoap(element, "Fault"));
        if (fault is null)
        {
            return null;
        }

        var code = fault.Descendants()
            .Where(element => HiXmlNamespaces.IsSoap(element, "Value") || element.Name.LocalName == "faultcode")
            .Select(element => element.Value)
            .FirstOrDefault();

        var reason = fault.Descendants()
            .Where(element => HiXmlNamespaces.IsSoap(element, "Text") || element.Name.LocalName == "faultstring")
            .Select(element => element.Value)
            .FirstOrDefault();

        return (code, reason);
    }
}
