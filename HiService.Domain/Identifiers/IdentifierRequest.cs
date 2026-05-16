using HiService.Domain.Common;

namespace HiService.Domain.Identifiers;

public sealed class IdentifierRequest : Entity
{
    private IdentifierRequest() { }

    public IdentifierRequest(
        IdentifierType identifierType,
        string requestPayload,
        string organisationId,
        string userId,
        string correlationId,
        string sourceIp)
    {
        IdentifierType = identifierType;
        RequestPayload = requestPayload;
        OrganisationId = organisationId;
        UserId = userId;
        CorrelationId = correlationId;
        SourceIp = sourceIp;
    }

    public IdentifierType IdentifierType { get; private set; }
    public string RequestPayload { get; private set; } = string.Empty;
    public string OrganisationId { get; private set; } = string.Empty;
    public string UserId { get; private set; } = string.Empty;
    public string CorrelationId { get; private set; } = string.Empty;
    public string SourceIp { get; private set; } = string.Empty;
    public IdentifierResponse? Response { get; private set; }
}
