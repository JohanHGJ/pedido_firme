namespace PedidoFirme.Domain.Evaluation;

public enum DispatchDecision
{
    ConfirmFirst,
    Dispatch,
    RequestPrepaidShipping,
    DoNotDispatchCashOnDelivery
}
