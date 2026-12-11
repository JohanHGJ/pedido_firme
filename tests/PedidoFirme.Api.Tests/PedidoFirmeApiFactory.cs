using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PedidoFirme.Api.Tests;

public sealed class PedidoFirmeApiFactory : WebApplicationFactory<Program>
{
    public const string ValidToken = "token-de-prueba-con-al-menos-32-caracteres";

    private readonly Dictionary<string, string> _settings = new()
    {
        ["Access:Tokens:pruebas"] = ValidToken
    };

    public static PedidoFirmeApiFactory With(params (string Key, string Value)[] settings)
    {
        var factory = new PedidoFirmeApiFactory();

        foreach (var (key, value) in settings)
            factory._settings[key] = value;

        return factory;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        foreach (var (key, value) in _settings)
            builder.UseSetting(key, value);
    }
}
