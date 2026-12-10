using PedidoFirme.Api.Authentication;
using PedidoFirme.Api.Mcp;
using PedidoFirme.Application.Evaluation;
using PedidoFirme.Domain.Evaluation;
using PedidoFirme.Domain.Evaluation.Rules;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<ApiTokenOptions>()
    .Bind(builder.Configuration.GetSection(ApiTokenOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IOrderEvaluator>(new OrderEvaluator(DispatchRules.Default));
builder.Services.AddSingleton<IEvaluationExplainer, SpanishEvaluationExplainer>();

// Sin estado: cada petición es independiente, así el servicio puede escalar a cero
// y atender desde cualquier instancia sin perder sesiones.
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<OrderEvaluationTools>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/mcp"),
    mcp => mcp.UseMiddleware<BearerTokenMiddleware>());

app.MapMcp("/mcp");

app.Run();

public partial class Program;
