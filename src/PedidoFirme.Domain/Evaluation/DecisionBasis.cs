namespace PedidoFirme.Domain.Evaluation;

public enum DecisionBasis
{
    NoBuyerHistory,
    NoFinishedOrders,
    NegativeExpectedValue,
    HighReturnRate,
    AcceptableRisk
}
