using HiService.Application.Abstractions;
using HiService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HiService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HiServiceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("HiService")));

        services.AddScoped<IIdentifierRequestStore, IdentifierRequestStore>();
        return services;
    }
}
