using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PedidoFirme.Api.Tests;

public sealed class PedidoFirmeApiFactory : WebApplicationFactory<Program>
{
    public const string ValidToken = "token-de-prueba-con-al-menos-32-caracteres";

    private string _apiToken = ValidToken;

    public static PedidoFirmeApiFactory WithToken(string apiToken) => new() { _apiToken = apiToken };

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("Authentication:ApiToken", _apiToken);
}
