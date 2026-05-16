using HiService.Domain.Common;

namespace HiService.Domain.Audit;

public sealed class AuditLog : Entity
{
    private AuditLog() { }

    public AuditLog(string userId, string organisationId, string requestType, bool success, string correlationId, string sourceIp)
    {
        UserId = userId;
        OrganisationId = organisationId;
        RequestType = requestType;
        Success = success;
        CorrelationId = correlationId;
        SourceIp = sourceIp;
        Timestamp = DateTimeOffset.UtcNow;
    }

    public string UserId { get; private set; } = string.Empty;
    public string OrganisationId { get; private set; } = string.Empty;
    public string RequestType { get; private set; } = string.Empty;
    public DateTimeOffset Timestamp { get; private set; }
    public bool Success { get; private set; }
    public string CorrelationId { get; private set; } = string.Empty;
    public string SourceIp { get; private set; } = string.Empty;
}
