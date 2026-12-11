using System.ComponentModel.DataAnnotations;

namespace PedidoFirme.Api.Access;

public sealed class AccessOptions : IValidatableObject
{
    public const string SectionName = "Access";
    public const int MinimumTokenLength = 32;

    // Permite probar el servidor sin token. Las peticiones anónimas comparten un cupo
    // más bajo que el de quienes tienen token.
    public bool AllowAnonymous { get; init; } = true;

    // Nombre de la persona y su token. En producción cada uno llega como variable de
    // entorno, por ejemplo Access__Tokens__johan.
    public Dictionary<string, string> Tokens { get; init; } = new(StringComparer.Ordinal);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!AllowAnonymous && Tokens.Count == 0)
            yield return new ValidationResult(
                "Sin acceso anónimo hace falta al menos un token (Access__Tokens__<nombre>).");

        foreach (var (name, token) in Tokens)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length < MinimumTokenLength)
                yield return new ValidationResult(
                    $"El token de '{name}' debe tener al menos {MinimumTokenLength} caracteres.");
        }

        var repeated = Tokens.Values.GroupBy(token => token, StringComparer.Ordinal).Any(group => group.Count() > 1);
        if (repeated)
            yield return new ValidationResult("Cada persona debe tener un token distinto.");
    }
}
