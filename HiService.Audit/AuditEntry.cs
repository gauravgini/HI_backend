namespace HiService.Audit;

public sealed record AuditEntry(
    string UserId,
    string OrganisationId,
    string RequestType,
    DateTimeOffset Timestamp,
    bool Success,
    string CorrelationId,
    string SourceIp);
