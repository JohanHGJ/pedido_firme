namespace PedidoFirme.Domain.Evaluation;

public interface IOrderEvaluator
{
    /// <param name="history">Nulo cuando aún no hay teléfono del comprador o Dropi no lo encontró.</param>
    /// <param name="policy">Nulo para usar <see cref="DecisionPolicy.Default"/>.</param>
    OrderEvaluation Evaluate(OrderEconomics economics, BuyerHistory? history, DecisionPolicy? policy = null);
}
