using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Sales.Commands.Delete
{
    public record SaleOrderDeleteCommand(Guid OrderId) : IRequest<Result<int>>;
    internal class SaleOrderDeleteCommandhandler(IUnitOfWork unitOfWork) : IRequestHandler<SaleOrderDeleteCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(SaleOrderDeleteCommand request, CancellationToken cancellationToken)
        {
            SaleOrder? order = await unitOfWork.Repository<SaleOrder>().SoftDeleteAsync(request.OrderId);
            if(order == null)
            {
                return Result<int>.Failure(0, "لم يتم العثور على الفاتورة...");
            }
            if(order.OrderDetails.Count > 0)
            {
                await DeleteOrderDetails(order);
            } else
            {
                order.OrderDetails = [.. unitOfWork.Repository<OrderDetail>().Entities.Where(x => x.OrderId == order.Id)];
                await DeleteOrderDetails(order);
            }

            if(order.InvoiceType == InvoiceType.Installment)
            {
                CustomerInstallment? customer = await unitOfWork.Repository<CustomerInstallment>()
                    .GetByNameAsync(x => x.CustomerId == order.CustomerId);
                CustomerInstallment? deleted = await unitOfWork.Repository<CustomerInstallment>().SoftDeleteAsync(customer.Id);
            }
            order.AddDomainEvent(new SaleOrderDeletedEvent(order));

            await unitOfWork.Save(cancellationToken);
            return await Result<int>.SuccessAsync(1, "تم حذف الفاتورة ....");
        }

        private async Task DeleteOrderDetails(SaleOrder order)
        {
            foreach(OrderDetail saleOrder in order.OrderDetails)
            {
                Product? item = await unitOfWork.Repository<Product>().GetByIdAsync(saleOrder.ProductId);
                item.Balance += saleOrder.Quantity;
                saleOrder.IsDeleted = true;
            }
        }
    }
}

