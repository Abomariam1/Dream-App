using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.Customers.Commands.Create;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentSaleOrders.Commands.Create;

public record InstallmentSaleOrderCreateCommand : IRequest<Result<int>>
{
    public int CustomerId { get; set; } = 0;
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public int VillageId { get; set; } = 0;
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal Payed { get; set; }
    public decimal Remain { get; set; }
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public int EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }
}

internal class InstallmentSaleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentSaleOrderCreateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(InstallmentSaleOrderCreateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Customer? cust = await unitOfWork.Repository<Customer>().GetByIdAsync(request.CustomerId);
            var village = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
            if(cust == null)
            {
                var newCust = new Customer()
                {
                    EntityId = Guid.CreateVersion7(),
                    Name = request.CustomerName,
                    Phone1 = request.Phone1,
                    Phone2 = request.Phone2,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    NationalCardId = request.NationalCardId,
                    Notes = request.Notes,
                    VillageId = request.VillageId,
                    VillageGuid = village.EntityId,
                    CreatedBy = request.CreatedBy,
                };
                cust = await unitOfWork.Repository<Customer>().AddAsync(newCust);
                cust.AddDomainEvent(new CreatedCustomerEvent(cust));
            }
            Employee? emp = await unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);

            List<OrderDetail>? ordt = new();
            foreach(var order in request.OrderDetails!)
            {
                OrderDetail detail = new()
                {
                    EntityId = Guid.CreateVersion7(),
                    OrderId = order.OrderId,
                    OrderGuid = order.OrderGuid,
                    ItemId = order.ItemId,
                    ItemGuid = order.ItemGuid,
                    Quantity = order.Quantity,
                    Price = order.Price,
                    CreatedBy = order.CreatedBy,
                };
                ordt.Add(detail);
            }
            InstallmentedSaleOrder instlmentSaleOrder = new()
            {
                EntityId = Guid.CreateVersion7(),
                OrderDate = request.OrderDate,
                TotalPrice = request.TotalPrice,
                TotalDiscount = request.TotalDiscount,
                OrderType = OrderType.Sell,
                InvoiceType = InvoiceType.Installment,
                EmployeeId = emp.Id,
                EmployeeGuid = emp.EntityId,
                TotalPayed = request.Payed,
                TotalRemaining = request.Remain,
                InstallmentValue = request.InstallmentValue,
                InstallmentPeriodInMonths = request.InstallmentPeriodInMonths,
                OrderDetails = ordt,
                CustomerId = cust.Id,
                CustomerGuid = cust.EntityId,
                CreatedBy = request.CreatedBy,
            };


            OrderDetalsCommand? orderDetails = new(ordt, unitOfWork);
            instlmentSaleOrder.OrderDetails = await orderDetails.AddSell();
            var addedOrder = await unitOfWork.Repository<Order>().AddAsync(instlmentSaleOrder);
            instlmentSaleOrder.AddDomainEvent(new InstalmentOrderCreatedEvent(instlmentSaleOrder));
            await unitOfWork.Save(cancellationToken);
        } catch(Exception e)
        {
            return await Result<int>.FailureAsync(e.Message);
        }
        return await Result<int>.SuccessAsync();
    }
}
