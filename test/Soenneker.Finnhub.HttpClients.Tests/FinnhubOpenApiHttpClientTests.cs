using Soenneker.Finnhub.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Finnhub.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FinnhubOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IFinnhubOpenApiHttpClient _httpclient;

    public FinnhubOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IFinnhubOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
