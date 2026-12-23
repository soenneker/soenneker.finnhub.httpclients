using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Finnhub.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.Finnhub.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class FinnhubOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="FinnhubOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFinnhubOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IFinnhubOpenApiHttpClient, FinnhubOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FinnhubOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFinnhubOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IFinnhubOpenApiHttpClient, FinnhubOpenApiHttpClient>();

        return services;
    }
}
