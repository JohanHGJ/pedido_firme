namespace PedidoFirme.Domain.Evaluation;

public sealed class DomainValidationException(string message) : Exception(message);
