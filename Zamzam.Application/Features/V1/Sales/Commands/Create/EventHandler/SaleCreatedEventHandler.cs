using MediatR;
using Zamzam.Application.Interfaces.Repositories;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create.EventHandler;

public class SaleCreatedEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<SaleCreatedEvent>
{
    public async Task Handle(SaleCreatedEvent notification, CancellationToken cancellationToken)
    {
        //if(notification.SaleOrder is InstallmentedSaleOrder installmentOrder)
        //{
        //    var customerInstallment = new CustomerInstallment
        //    {
        //        //Customer = notification.Customer,
        //        Balance = installmentOrder.TotalRemaining,
        //        InstalmentValue = installmentOrder.InstallmentValue,
        //        LastPayment = installmentOrder.OrderDate,
        //        CreatedBy = installmentOrder.CreatedBy,
        //        CreatedDate = installmentOrder.OrderDate,
        //    };

        //    await unitOfWork.Repository<CustomerInstallment>().AddAsync(customerInstallment);
        //    //await unitOfWork.Save(cancellationToken);
        //}
    }
}
