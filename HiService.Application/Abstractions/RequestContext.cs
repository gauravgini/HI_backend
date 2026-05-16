namespace HiService.Application.Abstractions;

public sealed record RequestContext(
    string UserId,
    string OrganisationId,
    string CorrelationId,
    string SourceIp);
