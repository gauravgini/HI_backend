using System.Xml;
using System.Xml.Schema;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HiService.Integration.HIService;

public interface IXmlSchemaValidator
{
    void Validate(string xml);
}

public sealed class XmlSchemaValidator : IXmlSchemaValidator
{
    private readonly HiServiceOptions _options;
    private readonly ILogger<XmlSchemaValidator> _logger;

    public XmlSchemaValidator(IOptions<HiServiceOptions> options, ILogger<XmlSchemaValidator> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public void Validate(string xml)
    {
        if (string.IsNullOrWhiteSpace(_options.SchemaPath) || !File.Exists(_options.SchemaPath))
        {
            _logger.LogDebug("HI Service XSD validation skipped because no schema path is configured.");
            return;
        }

        var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema };
        settings.Schemas.Add(null, _options.SchemaPath);
        settings.ValidationEventHandler += (_, args) =>
        {
            if (args.Severity == XmlSeverityType.Error)
            {
                throw new XmlSchemaValidationException(args.Message, args.Exception);
            }
        };

        using var stringReader = new StringReader(xml);
        using var reader = XmlReader.Create(stringReader, settings);
        while (reader.Read())
        {
        }
    }
}
