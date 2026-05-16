using HiService.Domain.Common;

namespace HiService.Domain.Identifiers;

public sealed class IdentifierResponse : Entity
{
    private IdentifierResponse() { }

    public IdentifierResponse(Guid identifierRequestId, bool success, string? identifier, string responsePayload, string? faultCode, string? faultReason)
    {
        IdentifierRequestId = identifierRequestId;
        Success = success;
        Identifier = identifier;
        ResponsePayload = responsePayload;
        FaultCode = faultCode;
        FaultReason = faultReason;
    }

    public Guid IdentifierRequestId { get; private set; }
    public bool Success { get; private set; }
    public string? Identifier { get; private set; }
    public string ResponsePayload { get; private set; } = string.Empty;
    public string? FaultCode { get; private set; }
    public string? FaultReason { get; private set; }
    public IdentifierRequest? IdentifierRequest { get; private set; }
}
