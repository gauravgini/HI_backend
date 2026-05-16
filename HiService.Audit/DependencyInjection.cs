using Microsoft.Extensions.DependencyInjection;

namespace HiService.Audit;

public static class DependencyInjection
{
    public static IServiceCollection AddAudit(this IServiceCollection services)
    {
        services.AddScoped<IAuditSink, DatabaseAuditSink>();
        return services;
    }
}
