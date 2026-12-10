using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;

namespace PedidoFirme.Api.Tests;

public class AuthenticationTests : IClassFixture<PedidoFirmeApiFactory>
{
    private const string InitializeRequest =
        """{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"tests","version":"1.0"}}}""";

    private readonly HttpClient _client;

    public AuthenticationTests(PedidoFirmeApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_does_not_require_a_token()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Mcp_rejects_requests_without_a_token()
    {
        var response = await _client.SendAsync(McpRequest(token: null));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("Bearer", response.Headers.WwwAuthenticate.ToString());
    }

    [Fact]
    public async Task Mcp_rejects_a_wrong_token()
    {
        var response = await _client.SendAsync(McpRequest("token-incorrecto-con-al-menos-32-caracteres"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Mcp_accepts_the_configured_token()
    {
        var response = await _client.SendAsync(McpRequest(PedidoFirmeApiFactory.ValidToken));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("corto")]
    public void Startup_fails_without_a_strong_token(string token)
    {
        using var factory = PedidoFirmeApiFactory.WithToken(token);

        Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
    }

    private static HttpRequestMessage McpRequest(string? token)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(InitializeRequest, Encoding.UTF8, "application/json")
        };
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return request;
    }
}
