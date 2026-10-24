using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Commands.Create;

public class InstallmentPaymentCreatedEvent(Installment installment): BaseEvent
{
    public Installment Installment { get; } = installment;
}
