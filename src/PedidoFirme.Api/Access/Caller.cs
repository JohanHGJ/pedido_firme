namespace PedidoFirme.Api.Access;

public enum CallerKind
{
    Anonymous,
    TokenHolder
}

public sealed record Caller(CallerKind Kind, string Id)
{
    private static readonly object ItemKey = new();

    public static Caller Anonymous(string clientAddress) => new(CallerKind.Anonymous, clientAddress);

    public static Caller TokenHolder(string name) => new(CallerKind.TokenHolder, name);

    public void AttachTo(HttpContext context) => context.Items[ItemKey] = this;

    public static Caller From(HttpContext context) =>
        context.Items.TryGetValue(ItemKey, out var value) && value is Caller caller
            ? caller
            : throw new InvalidOperationException("La petición no pasó por el control de acceso.");
}
