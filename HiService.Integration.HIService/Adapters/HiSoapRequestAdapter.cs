using System.Xml.Linq;
using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Integration.HIService.Soap;
using HiService.Integration.HIService.Xml;
using Microsoft.Extensions.Options;

namespace HiService.Integration.HIService.Adapters;

public sealed class HiSoapRequestAdapter : IHiSoapRequestAdapter
{
    private readonly HiServiceOptions _options;

    public HiSoapRequestAdapter(IOptions<HiServiceOptions> options)
    {
        _options = options.Value;
    }

    public HiSoapRequest CreateIhiSearch(IhiSearchRequest request, RequestContext context) =>
        Create(_options.IhiAction, context,
            new XElement(HiXmlNamespaces.HiCommonV5 + "searchIHI",
                Required("familyName", request.FamilyName),
                Required("givenName", request.GivenName),
                Required("dateOfBirth", request.DateOfBirth.ToString("yyyy-MM-dd")),
                Required("sex", request.Sex),
                Optional("medicareCardNumber", request.MedicareCardNumber),
                Optional("dvaFileNumber", request.DvaFileNumber)));

    public HiSoapRequest CreateHpioSearch(HpioSearchRequest request, RequestContext context) =>
        Create(_options.HpioAction, context,
            new XElement(HiXmlNamespaces.HiCommonV5 + "searchHPIO",
                Required("organisationName", request.OrganisationName),
                Optional("hpio", request.Hpio),
                Optional("abn", request.Abn)));

    public HiSoapRequest CreateHpiiSearch(HpiiSearchRequest request, RequestContext context) =>
        Create(_options.HpiiAction, context,
            new XElement(HiXmlNamespaces.HiCommonV5 + "searchHPII",
                Required("familyName", request.FamilyName),
                Required("givenName", request.GivenName),
                Optional("providerNumber", request.ProviderNumber),
                Optional("ahpraRegistrationNumber", request.AhpraRegistrationNumber)));

    private HiSoapRequest Create(string action, RequestContext context, XElement body)
    {
        var envelope = new XDocument(
            new XElement(HiXmlNamespaces.Soap12 + "Envelope",
                new XAttribute(XNamespace.Xmlns + HiXmlNamespaces.SoapPrefix, HiXmlNamespaces.Soap12),
                new XAttribute(XNamespace.Xmlns + HiXmlNamespaces.AddressingPrefix, HiXmlNamespaces.Addressing2005),
                new XAttribute(XNamespace.Xmlns + HiXmlNamespaces.HiPrefix, HiXmlNamespaces.HiCommonV5),
                new XAttribute(XNamespace.Xmlns + HiXmlNamespaces.WsSecurityPrefix, HiXmlNamespaces.WsSecurityExtensions),
                new XAttribute(XNamespace.Xmlns + HiXmlNamespaces.WsSecurityUtilityPrefix, HiXmlNamespaces.WsSecurityUtility),
                new XElement(HiXmlNamespaces.Soap12 + "Header",
                    new XElement(HiXmlNamespaces.Addressing2005 + "Action", action),
                    new XElement(HiXmlNamespaces.Addressing2005 + "MessageID", $"urn:uuid:{Guid.NewGuid()}"),
                    CreateProductHeader(),
                    CreateUserHeader(context)),
                new XElement(HiXmlNamespaces.Soap12 + "Body", body)));

        return new HiSoapRequest(action, envelope.ToString(SaveOptions.DisableFormatting));
    }

    private XElement CreateProductHeader() =>
        new(HiXmlNamespaces.HiCommonV5 + "productHeader",
            Required("productName", _options.ProductName),
            Required("productVersion", _options.ProductVersion));

    private static XElement CreateUserHeader(RequestContext context) =>
        new(HiXmlNamespaces.HiCommonV5 + "userHeader",
            Required("userId", context.UserId),
            Required("organisationId", context.OrganisationId),
            Required("correlationId", context.CorrelationId));

    private static XElement Required(string localName, string value) =>
        new(HiXmlNamespaces.HiCommonV5 + localName, value);

    private static XElement? Optional(string localName, string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : new XElement(HiXmlNamespaces.HiCommonV5 + localName, value);
}
