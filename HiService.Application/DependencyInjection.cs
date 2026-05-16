using HiService.Application.Abstractions;
using HiService.Application.Identifiers;
using Microsoft.Extensions.DependencyInjection;

namespace HiService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IHiIdentifierService, HiIdentifierService>();
        return services;
    }
}
