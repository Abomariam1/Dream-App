using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Sales.Handlers;

public record CreateSaleOrderCommand : IRequest<SaleOrder>
{
    public Customer Customer { get; set; } = new();
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public Guid[]? SalesTeam { get; set; }
    public Guid EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }

}

internal class CreateSaleInvoiceCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateSaleOrderCommand, SaleOrder>
{
    public async Task<SaleOrder> Handle(CreateSaleOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new SaleOrder
        {
            Id = Guid.CreateVersion7(),
            Customer = request.Customer,
            OrderDate = request.OrderDate,
            TotalPrice = request.TotalPrice,
            TotalDiscount = request.TotalDiscount,
            TotalPayed = request.TotalPayed,
            TotalRemaining = request.TotalRemaining,
            SalesTeams = request.SalesTeam?.Length > 0 ?
                        ((ICollection<SalesTeam>)request.SalesTeam?.Select(x => new SalesTeam { EmployeeId = x })!)
                        : [],
            EmployeeId = request.EmployeeId,
            OrderDetails = (ICollection<OrderDetail>)(request.OrderDetails != null ? request.OrderDetails?.Select(x => new OrderDetail
            {
                ProductId = x.ProductId,
                Quantity = x.Quantity,
                Price = x.Price,
                Discount = x.Discount,
                TotalPrice = x.Total
            }) : []),
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.UtcNow
        };
        var savedOrder = await unitOfWork.Repository<SaleOrder>().AddAsync(order);
        return savedOrder;
    }
}
