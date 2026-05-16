namespace HiService.Audit;

public interface IAuditSink
{
    Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken);
}
