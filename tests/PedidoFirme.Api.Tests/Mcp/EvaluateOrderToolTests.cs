using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace PedidoFirme.Api.Tests.Mcp;

public class EvaluateOrderToolTests : IClassFixture<PedidoFirmeApiFactory>, IAsyncLifetime
{
    private const string ToolName = "evaluar_pedido";

    private readonly PedidoFirmeApiFactory _factory;
    private McpClient _client = null!;

    public EvaluateOrderToolTests(PedidoFirmeApiFactory factory) => _factory = factory;

    public async Task InitializeAsync()
    {
        var httpClient = _factory.CreateClient();
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri(httpClient.BaseAddress!, "/mcp"),
                AdditionalHeaders = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {PedidoFirmeApiFactory.ValidToken}"
                }
            },
            httpClient);

        _client = await McpClient.CreateAsync(transport);
    }

    public async Task DisposeAsync() => await _client.DisposeAsync();

    [Fact]
    public async Task Tool_is_listed_as_read_only()
    {
        var tools = await _client.ListToolsAsync();

        var tool = Assert.Single(tools, t => t.Name == ToolName);
        Assert.True(tool.ProtocolTool.Annotations?.ReadOnlyHint);
        Assert.False(tool.ProtocolTool.Annotations?.DestructiveHint);
    }

    [Fact]
    public async Task Buyer_with_half_returns_gets_prepaid_shipping()
    {
        var result = await Call(new()
        {
            ["salePrice"] = 97_000,
            ["productCost"] = 50_000,
            ["shippingCost"] = 16_000,
            ["deliveryPercent"] = 50,
            ["returnPercent"] = 50
        });

        Assert.NotEqual(true, result.IsError);
        var content = Structured(result);
        Assert.Equal("RequestPrepaidShipping", content.GetProperty("decision").GetString());
        Assert.Equal(7_500m, content.GetProperty("expectedValue").GetDecimal());
        Assert.Contains("por adelantado", content.GetProperty("explanation").GetString());
        Assert.Equal(16_000m, content.GetProperty("input").GetProperty("shippingCost").GetDecimal());
    }

    [Fact]
    public async Task Amounts_are_whole_pesos_and_rates_have_four_decimals()
    {
        var result = await Call(new()
        {
            ["salePrice"] = 97_000,
            ["productCost"] = 50_000,
            ["shippingCost"] = 16_000,
            ["deliveryPercent"] = 33.33,
            ["returnPercent"] = 66.67
        });

        var content = Structured(result);
        Assert.Equal(-335m, content.GetProperty("expectedValue").GetDecimal());
        Assert.Equal(0.6596m, content.GetProperty("breakEvenReturnRate").GetDecimal());
    }

    [Fact]
    public async Task Buyer_without_history_is_confirmed_first()
    {
        var result = await Call(new()
        {
            ["salePrice"] = 97_000,
            ["productCost"] = 50_000,
            ["shippingCost"] = 16_000
        });

        var content = Structured(result);
        Assert.Equal("ConfirmFirst", content.GetProperty("decision").GetString());
        Assert.Equal(JsonValueKind.Null, content.GetProperty("expectedValue").ValueKind);
    }

    [Fact]
    public async Task Invalid_price_returns_the_domain_message()
    {
        var result = await Call(new()
        {
            ["salePrice"] = 0,
            ["productCost"] = 50_000,
            ["shippingCost"] = 16_000
        });

        Assert.True(result.IsError);
        Assert.Contains("precio de venta", ErrorText(result));
    }

    [Fact]
    public async Task Only_one_buyer_percentage_is_rejected()
    {
        var result = await Call(new()
        {
            ["salePrice"] = 97_000,
            ["productCost"] = 50_000,
            ["shippingCost"] = 16_000,
            ["deliveryPercent"] = 80
        });

        Assert.True(result.IsError);
        Assert.Contains("ambos porcentajes", ErrorText(result));
    }

    private Task<CallToolResult> Call(Dictionary<string, object?> arguments) =>
        _client.CallToolAsync(ToolName, arguments).AsTask();

    private static JsonElement Structured(CallToolResult result) =>
        Assert.IsType<JsonElement>(result.StructuredContent);

    private static string ErrorText(CallToolResult result) =>
        string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
}
