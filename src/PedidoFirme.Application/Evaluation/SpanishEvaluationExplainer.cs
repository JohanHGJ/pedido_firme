using System.Globalization;
using PedidoFirme.Domain.Evaluation;

namespace PedidoFirme.Application.Evaluation;

public sealed class SpanishEvaluationExplainer : IEvaluationExplainer
{
    // Requiere ICU en el entorno de ejecución; sin ella, "es-CO" no da formato de pesos.
    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");

    public string Explain(OrderEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(evaluation);

        return evaluation.Basis switch
        {
            DecisionBasis.NoBuyerHistory =>
                "No hay historial del comprador: falta su teléfono o Dropi no lo encontró. Confirma antes de despachar.",

            DecisionBasis.NoFinishedOrders =>
                "El comprador no tiene pedidos terminados en Dropi. Confirma antes de despachar.",

            DecisionBasis.NegativeExpectedValue =>
                $"Con {Percent(evaluation.ReturnRate)} de devoluciones, el pedido pierde {Money(-evaluation.ExpectedValue)} en promedio. Solo conviene con pago anticipado.",

            DecisionBasis.HighReturnRate =>
                $"Deja {Money(evaluation.ExpectedValue)} en promedio, pero el comprador devuelve {Percent(evaluation.ReturnRate)} de sus pedidos. Pide el envío ({Money(evaluation.LossIfReturned)}) por adelantado.",

            DecisionBasis.AcceptableRisk =>
                $"Deja {Money(evaluation.ExpectedValue)} en promedio y el comprador devuelve {Percent(evaluation.ReturnRate)} de sus pedidos. Se puede despachar.",

            _ => throw new ArgumentOutOfRangeException(nameof(evaluation), evaluation.Basis, "Fundamento de decisión sin explicación.")
        };
    }

    private static string Money(decimal? value) =>
        (value ?? throw MissingValue()).ToString("C0", Colombia);

    private static string Percent(decimal? rate) =>
        (rate ?? throw MissingValue()).ToString("P0", Colombia);

    private static InvalidOperationException MissingValue() =>
        new("La evaluación no trae la tasa o el valor esperado que su fundamento requiere.");
}
