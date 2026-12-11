using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PedidoFirme.Api.Tests;

public class ApiInfoTests : IClassFixture<PedidoFirmeApiFactory>
{
    private const string Documentation = "https://github.com/JohanHGJ/pedido_firme#readme";

    private readonly HttpClient _client;

    public ApiInfoTests(PedidoFirmeApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Root_describes_the_api_and_links_the_documentation()
    {
        var response = await _client.GetAsync("/");
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Pedido Firme", content.GetProperty("name").GetString());
        Assert.Equal(Documentation, content.GetProperty("documentation").GetString());
        Assert.Contains(
            content.GetProperty("endpoints").EnumerateArray(),
            endpoint => endpoint.GetProperty("path").GetString() == "/mcp");
    }

    [Fact]
    public async Task Unknown_route_answers_with_json_and_the_documentation_link()
    {
        var response = await _client.GetAsync("/no-existe");
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(Documentation, content.GetProperty("documentation").GetString());
    }
}
