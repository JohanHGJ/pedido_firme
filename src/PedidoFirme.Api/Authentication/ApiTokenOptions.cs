using System.ComponentModel.DataAnnotations;

namespace PedidoFirme.Api.Authentication;

public sealed class ApiTokenOptions
{
    public const string SectionName = "Authentication";

    // En producción llega como la variable de entorno Authentication__ApiToken.
    [Required(AllowEmptyStrings = false, ErrorMessage = "Falta configurar el token de la API (Authentication__ApiToken).")]
    [MinLength(32, ErrorMessage = "El token de la API debe tener al menos 32 caracteres.")]
    public string ApiToken { get; init; } = string.Empty;
}
