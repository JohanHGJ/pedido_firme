namespace PedidoFirme.Domain.Evaluation;

/// <summary>
/// Montos en COP y tasas de 0 a 1. <see cref="ReturnRate"/> y <see cref="ExpectedValue"/>
/// son nulos cuando el comprador no tiene pedidos terminados.
/// </summary>
public sealed record OrderEvaluation(
    DispatchDecision Decision,
    DecisionBasis Basis,
    decimal MarginIfDelivered,
    decimal LossIfReturned,
    decimal BreakEvenReturnRate,
    decimal? ReturnRate,
    decimal? ExpectedValue);
