using System.Text.Json;
using ModelContextProtocol.Client;

namespace PedidoFirme.Api.Tests.Mcp;

public class WhatsAppGuideToolTests : IClassFixture<PedidoFirmeApiFactory>, IAsyncLifetime
{
    private const string ToolName = "guia_whatsapp";

    private readonly PedidoFirmeApiFactory _factory;
    private McpClient _client = null!;

    public WhatsAppGuideToolTests(PedidoFirmeApiFactory factory) => _factory = factory;

    public async Task InitializeAsync()
    {
        var httpClient = _factory.CreateClient();
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions { Endpoint = new Uri(httpClient.BaseAddress!, "/mcp") },
            httpClient);

        _client = await McpClient.CreateAsync(transport);
    }

    public async Task DisposeAsync() => await _client.DisposeAsync();

    [Fact]
    public void Server_tells_claude_how_to_combine_the_tools()
    {
        Assert.Contains("guia_whatsapp", _client.ServerInstructions);
        Assert.Contains("evaluar_pedido", _client.ServerInstructions);
    }

    [Fact]
    public async Task Guide_is_listed_as_read_only()
    {
        var tools = await _client.ListToolsAsync();

        var tool = Assert.Single(tools, t => t.Name == ToolName);
        Assert.True(tool.ProtocolTool.Annotations?.ReadOnlyHint);
    }

    [Fact]
    public async Task Guide_returns_both_paths_in_order_with_safety_rules()
    {
        var result = await _client.CallToolAsync(ToolName, new Dictionary<string, object?>());

        Assert.NotEqual(true, result.IsError);
        var content = JsonSerializer.Deserialize<JsonElement>(result.StructuredContent!.Value.GetRawText());

        var review = content.GetProperty("reviewAChat").EnumerateArray().ToList();
        Assert.Equal(Enumerable.Range(1, review.Count), review.Select(step => step.GetProperty("number").GetInt32()));
        Assert.NotEmpty(content.GetProperty("connectOfficialApi").EnumerateArray());
        Assert.Contains(
            content.GetProperty("safetyRules").EnumerateArray(),
            rule => rule.GetString()!.Contains("código QR"));
    }
}
