using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Purchases.Commands.Update;

public record PurchaseUpdateCommand : IRequest<Result<Guid>>
{
    public Guid OrderId { get; set; }
    public required DateTime OrderDate { get; set; }
    public required decimal TotalPrice { get; set; }
    public required decimal TotalDiscount { get; set; }
    public required InvoiceType InvoiceType { get; set; }
    public required Guid EmployeeId { get; set; }
    public required Guid SupplierId { get; set; }
    public List<OrderDetailsDto> Details { get; set; } = [];
    public Guid UpdatedBy { get; set; }
}

internal class PurchaseUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<PurchaseUpdateCommand, Result<Guid>>
{

    public async Task<Result<Guid>> Handle(PurchaseUpdateCommand request, CancellationToken cancellationToken)
    {
        PurchaseOrder? oldOrder = await unitOfWork.Repository<PurchaseOrder>().Entities
            .Include(x => x.OrderDetails)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken: cancellationToken);

        if(oldOrder == null)
            return await Result<Guid>.FailureAsync(Guid.Empty, "لم يتم العثور على الفاتورة");

        List<Product> items = [];
        List<OrderDetail>? od = [];

        oldOrder.OrderDate = request.OrderDate;
        oldOrder.TotalPrice = request.TotalPrice;
        oldOrder.TotalDiscount = request.TotalDiscount;
        oldOrder.InvoiceType = request.InvoiceType;
        oldOrder.EmployeeId = request.EmployeeId;
        oldOrder.SupplierId = request.SupplierId;

        request.Details.ForEach(async dt =>
        {
            OrderDetail? newdt = new()
            {
                OrderId = dt.OrderId,
                ProductId = dt.ProductId,
                Price = dt.Price,
                Quantity = dt.Quantity,
                Discount = dt.Discount,
            };

            od.Add(newdt);
            Product? product = await unitOfWork.Repository<Product>().GetByIdAsync(dt.ProductId);
            OrderDetail? qt = oldOrder.OrderDetails.FirstOrDefault(x => x.OrderId == dt.OrderId && x.ProductId == dt.ProductId);
            product.Balance = qt!.Quantity == dt.Quantity ? product.Balance : product.Balance;
        });

        oldOrder.OrderDetails = od;

        return await Result<Guid>.SuccessAsync(request.OrderId);
    }
}
