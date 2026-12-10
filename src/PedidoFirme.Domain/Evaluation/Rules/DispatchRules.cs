namespace PedidoFirme.Domain.Evaluation.Rules;

public static class DispatchRules
{
    // El orden importa: gana la primera regla que aplica. Sin historial no hay valor esperado,
    // y un pedido que pierde plata no se salva por tener poco riesgo.
    public static IReadOnlyList<IDispatchRule> Default { get; } =
    [
        new MissingBuyerHistoryRule(),
        new NegativeExpectedValueRule(),
        new HighReturnRateRule(),
        new AcceptableRiskRule()
    ];
}
