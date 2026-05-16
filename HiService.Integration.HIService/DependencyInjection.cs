using System.Net;
using System.Security.Cryptography.X509Certificates;
using HiService.Application.Abstractions;
using HiService.Integration.HIService.Adapters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;

namespace HiService.Integration.HIService;

public static class DependencyInjection
{
    public static IServiceCollection AddHiServiceIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<HiServiceOptions>(configuration.GetSection(HiServiceOptions.SectionName));
        services.AddSingleton<IHiSoapRequestAdapter, HiSoapRequestAdapter>();
        services.AddSingleton<IHiSoapResponseAdapter, HiSoapResponseAdapter>();
        services.AddSingleton<IXmlSchemaValidator, XmlSchemaValidator>();
        services.AddScoped<IHiSoapClient, HiSoapClient>();

        services.AddHttpClient<IHiSoapTransportAdapter, HiSoapTransportAdapter>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<HiServiceOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .ConfigurePrimaryHttpMessageHandler(provider =>
            {
                var options = provider.GetRequiredService<IOptions<HiServiceOptions>>().Value;
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    ClientCertificateOptions = ClientCertificateOption.Manual
                };

                if (!string.IsNullOrWhiteSpace(options.ClientCertificatePath))
                {
                    handler.ClientCertificates.Add(new X509Certificate2(
                        options.ClientCertificatePath,
                        options.ClientCertificatePassword,
                        X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.EphemeralKeySet));
                }

                return handler;
            })
            .AddPolicyHandler(HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(response => response.StatusCode == HttpStatusCode.TooManyRequests)
                .WaitAndRetryAsync(3, retry => TimeSpan.FromMilliseconds(200 * Math.Pow(2, retry))));

        return services;
    }
}
