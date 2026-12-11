using Microsoft.AspNetCore.Http.Timeouts;
using PedidoFirme.Api.Access;
using PedidoFirme.Api.Info;
using PedidoFirme.Api.Mcp;
using PedidoFirme.Api.RateLimiting;
using PedidoFirme.Api.RequestLimits;
using PedidoFirme.Application.Evaluation;
using PedidoFirme.Domain.Evaluation;
using PedidoFirme.Domain.Evaluation.Rules;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<AccessOptions>()
    .Bind(builder.Configuration.GetSection(AccessOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddMcpRateLimiting(builder.Configuration);

builder.Services.AddRequestTimeouts(options =>
    options.DefaultPolicy = new RequestTimeoutPolicy { Timeout = TimeSpan.FromSeconds(15) });

builder.Services.AddSingleton<IOrderEvaluator>(new OrderEvaluator(DispatchRules.Default));
builder.Services.AddSingleton<IEvaluationExplainer, SpanishEvaluationExplainer>();

// Sin estado: cada petición es independiente, así el servicio puede escalar a cero
// y atender desde cualquier instancia sin perder sesiones ni acumular memoria por cliente.
builder.Services
    .AddMcpServer(options => options.ServerInstructions = ServerInstructions.Text)
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<OrderEvaluationTools>()
    .WithTools<WhatsAppGuideTools>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapApiInfo();

// El orden importa: primero se descarta lo que es demasiado grande, luego se identifica
// a quien llama y por último se aplica el cupo, que depende de esa identidad.
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/mcp"),
    mcp =>
    {
        mcp.UseMiddleware<RequestSizeLimitMiddleware>();
        mcp.UseMiddleware<AccessControlMiddleware>();
        mcp.UseRateLimiter();
    });

app.UseRequestTimeouts();

app.MapMcp("/mcp");

app.Run();

public partial class Program;
