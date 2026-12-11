using System.Net;
using Microsoft.Extensions.Options;

namespace PedidoFirme.Api.Tests;

public class RateLimitingTests
{
    [Fact]
    public async Task Anonymous_client_is_limited_and_told_when_to_retry()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:AnonymousPerClientPerMinute", "2"));
        var client = factory.CreateClient();

        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.10"));
        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.10"));
        var third = await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.10"));

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.NotNull(third.Headers.RetryAfter);
    }

    [Fact]
    public async Task Each_anonymous_address_has_its_own_quota()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:AnonymousPerClientPerMinute", "1"));
        var client = factory.CreateClient();

        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.10"));
        var sameAddress = await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.10"));
        var otherAddress = await client.SendAsync(McpRequests.Create(clientIp: "198.51.100.7"));

        Assert.Equal(HttpStatusCode.TooManyRequests, sameAddress.StatusCode);
        Assert.Equal(HttpStatusCode.OK, otherAddress.StatusCode);
    }

    [Fact]
    public async Task Anonymous_pool_caps_traffic_from_many_addresses()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:AnonymousTotalPerMinute", "2"));
        var client = factory.CreateClient();

        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.1"));
        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.2"));
        var third = await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.3"));

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }

    [Fact]
    public async Task Token_holders_keep_working_when_the_anonymous_pool_is_exhausted()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:AnonymousTotalPerMinute", "1"));
        var client = factory.CreateClient();

        await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.1"));
        var anonymous = await client.SendAsync(McpRequests.Create(clientIp: "203.0.113.2"));
        var withToken = await client.SendAsync(McpRequests.Create(PedidoFirmeApiFactory.ValidToken));

        Assert.Equal(HttpStatusCode.TooManyRequests, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    [Fact]
    public async Task Token_holder_has_its_own_limit()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:TokenHolderPerMinute", "1"));
        var client = factory.CreateClient();

        await client.SendAsync(McpRequests.Create(PedidoFirmeApiFactory.ValidToken));
        var second = await client.SendAsync(McpRequests.Create(PedidoFirmeApiFactory.ValidToken));

        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
    }

    [Fact]
    public async Task Oversized_requests_are_rejected()
    {
        using var factory = new PedidoFirmeApiFactory();
        var client = factory.CreateClient();
        var padding = new string('x', 20_000);
        var body = $$$"""{"jsonrpc":"2.0","id":1,"method":"ping","params":{"relleno":"{{{padding}}}"}}""";

        var response = await client.SendAsync(McpRequests.Create(body: body));

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public void Startup_fails_with_an_invalid_limit()
    {
        using var factory = PedidoFirmeApiFactory.With(("RateLimiting:MaxConcurrentRequests", "0"));

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }
}
