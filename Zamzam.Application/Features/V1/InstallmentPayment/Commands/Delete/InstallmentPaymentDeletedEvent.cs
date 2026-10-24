using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Commands.Delete;
public class InstallmentPaymentDeletedEvent(Installment installment): BaseEvent
{
    public Installment Installment { get; } = installment;
}

