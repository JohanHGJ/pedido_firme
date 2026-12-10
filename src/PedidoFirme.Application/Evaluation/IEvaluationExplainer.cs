using PedidoFirme.Domain.Evaluation;

namespace PedidoFirme.Application.Evaluation;

public interface IEvaluationExplainer
{
    string Explain(OrderEvaluation evaluation);
}
