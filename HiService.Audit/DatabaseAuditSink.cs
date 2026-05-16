using HiService.Domain.Audit;
using HiService.Infrastructure.Persistence;

namespace HiService.Audit;

public sealed class DatabaseAuditSink : IAuditSink
{
    private readonly HiServiceDbContext _dbContext;

    public DatabaseAuditSink(HiServiceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        _dbContext.AuditLogs.Add(new AuditLog(
            entry.UserId,
            entry.OrganisationId,
            entry.RequestType,
            entry.Success,
            entry.CorrelationId,
            entry.SourceIp));

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
