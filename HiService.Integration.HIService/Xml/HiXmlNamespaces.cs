using System.Xml;
using System.Xml.Linq;

namespace HiService.Integration.HIService.Xml;

public static class HiXmlNamespaces
{
    public static readonly XNamespace Soap12 = "http://www.w3.org/2003/05/soap-envelope";
    public static readonly XNamespace Soap11 = "http://schemas.xmlsoap.org/soap/envelope/";
    public static readonly XNamespace Addressing2005 = "http://www.w3.org/2005/08/addressing";
    public static readonly XNamespace Addressing2004 = "http://schemas.xmlsoap.org/ws/2004/08/addressing";
    public static readonly XNamespace HiCommonV5 = "http://ns.electronichealth.net.au/hi/xsd/common/5.0";
    public static readonly XNamespace HiServiceV5 = "http://ns.electronichealth.net.au/hi/svc/5.0";
    public static readonly XNamespace XmlDigitalSignature = "http://www.w3.org/2000/09/xmldsig#";
    public static readonly XNamespace WsSecurityUtility = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";
    public static readonly XNamespace WsSecurityExtensions = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";

    public const string SoapPrefix = "soap";
    public const string AddressingPrefix = "wsa";
    public const string HiPrefix = "hi";
    public const string WsSecurityPrefix = "wsse";
    public const string WsSecurityUtilityPrefix = "wsu";
    public const string SignaturePrefix = "ds";

    private static readonly ISet<XNamespace> KnownSoapNamespaces = new HashSet<XNamespace>
    {
        Soap12,
        Soap11
    };

    private static readonly ISet<XNamespace> KnownHiNamespaces = new HashSet<XNamespace>
    {
        HiCommonV5,
        HiServiceV5
    };

    public static XmlNamespaceManager CreateNamespaceManager(XmlNameTable nameTable)
    {
        var manager = new XmlNamespaceManager(nameTable);
        manager.AddNamespace(SoapPrefix, Soap12.NamespaceName);
        manager.AddNamespace("soap11", Soap11.NamespaceName);
        manager.AddNamespace(AddressingPrefix, Addressing2005.NamespaceName);
        manager.AddNamespace("wsa04", Addressing2004.NamespaceName);
        manager.AddNamespace(HiPrefix, HiCommonV5.NamespaceName);
        manager.AddNamespace("hisvc", HiServiceV5.NamespaceName);
        manager.AddNamespace(WsSecurityPrefix, WsSecurityExtensions.NamespaceName);
        manager.AddNamespace(WsSecurityUtilityPrefix, WsSecurityUtility.NamespaceName);
        manager.AddNamespace(SignaturePrefix, XmlDigitalSignature.NamespaceName);
        return manager;
    }

    public static bool IsSoap(XElement element, string localName) =>
        element.Name.LocalName == localName && KnownSoapNamespaces.Contains(element.Name.Namespace);

    public static bool IsHiSchema(XElement element, params string[] localNames) =>
        localNames.Contains(element.Name.LocalName) && KnownHiNamespaces.Contains(element.Name.Namespace);

    public static IEnumerable<XElement> DescendantsInHiSchemas(this XContainer container, params string[] localNames) =>
        container.Descendants().Where(element => IsHiSchema(element, localNames));
}
