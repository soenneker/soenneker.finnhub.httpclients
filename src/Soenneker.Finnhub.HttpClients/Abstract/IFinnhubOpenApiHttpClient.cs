using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Finnhub.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Finnhub.
/// </summary>
public interface IFinnhubOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Finnhub client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
