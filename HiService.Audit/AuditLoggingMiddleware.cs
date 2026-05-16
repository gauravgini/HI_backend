using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HiService.Audit;

public sealed class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuditSink auditSink)
    {
        var success = false;
        try
        {
            await _next(context);
            success = context.Response.StatusCode < 500;
        }
        finally
        {
            if (context.Request.Path.StartsWithSegments("/api/identifiers"))
            {
                var correlationId = context.Response.Headers.TryGetValue("X-Correlation-ID", out var header)
                    ? header.ToString()
                    : Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

                var entry = new AuditEntry(
                    context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? context.User.FindFirstValue("sub") ?? "anonymous",
                    context.User.FindFirstValue("organisation") ?? context.User.FindFirstValue("org_id") ?? "unknown",
                    $"{context.Request.Method} {context.Request.Path}",
                    DateTimeOffset.UtcNow,
                    success,
                    correlationId,
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown");

                try
                {
                    await auditSink.WriteAsync(entry, context.RequestAborted);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to write audit log for CorrelationId={CorrelationId}", correlationId);
                }
            }
        }
    }
}
