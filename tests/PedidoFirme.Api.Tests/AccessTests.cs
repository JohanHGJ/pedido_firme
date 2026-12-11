using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace PedidoFirme.Api.Tests;

public class AccessTests : IClassFixture<PedidoFirmeApiFactory>
{
    private readonly HttpClient _client;

    public AccessTests(PedidoFirmeApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_is_public()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Mcp_accepts_anonymous_requests_by_default()
    {
        var response = await _client.SendAsync(McpRequests.Create());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Mcp_accepts_a_configured_token()
    {
        var response = await _client.SendAsync(McpRequests.Create(PedidoFirmeApiFactory.ValidToken));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Mcp_rejects_a_wrong_token_instead_of_treating_it_as_anonymous()
    {
        var response = await _client.SendAsync(McpRequests.Create("token-incorrecto-con-al-menos-32-caracteres"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.ToString());
    }

    [Fact]
    public async Task Mcp_requires_a_token_when_anonymous_access_is_disabled()
    {
        using var factory = PedidoFirmeApiFactory.With(("Access:AllowAnonymous", "false"));
        var client = factory.CreateClient();

        var anonymous = await client.SendAsync(McpRequests.Create());
        var withToken = await client.SendAsync(McpRequests.Create(PedidoFirmeApiFactory.ValidToken));

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    [Fact]
    public void Startup_fails_with_a_short_token()
    {
        using var factory = PedidoFirmeApiFactory.With(("Access:Tokens:pruebas", "corto"));

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }

    [Fact]
    public void Startup_fails_when_two_people_share_a_token()
    {
        using var factory = PedidoFirmeApiFactory.With(("Access:Tokens:otra", PedidoFirmeApiFactory.ValidToken));

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }

    [Fact]
    public void Startup_fails_without_anonymous_access_and_without_tokens()
    {
        using var factory = new EmptyTokensFactory();

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }

    private sealed class EmptyTokensFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.UseSetting("Access:AllowAnonymous", "false");
    }
}
