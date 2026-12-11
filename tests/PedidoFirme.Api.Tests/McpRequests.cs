using System.Net.Http.Headers;
using System.Text;

namespace PedidoFirme.Api.Tests;

internal static class McpRequests
{
    public const string Initialize =
        """{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"tests","version":"1.0"}}}""";

    public static HttpRequestMessage Create(string? token = null, string? clientIp = null, string body = Initialize)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (clientIp is not null)
            request.Headers.Add("CF-Connecting-IP", clientIp);

        return request;
    }
}
