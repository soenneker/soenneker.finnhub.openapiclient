using Soenneker.Tests.HostedUnit;

namespace Soenneker.Finnhub.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FinnhubOpenApiClientTests : HostedUnitTest
{
    public FinnhubOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
