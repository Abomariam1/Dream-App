using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.InstallmentPayment.Commands.Update;

public class InstallmentPaymentUpdatedEvent(Installment installment): BaseEvent
{
    public Installment Installment { get; } = installment;
}
