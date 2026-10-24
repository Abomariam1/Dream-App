using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.ReturnSales.Commands.Create;

public record ReturnSaleCreateCommand : IRequest<Result<ReturnSaleRespons>>
{
    public int ContractId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; } // Cash || Installment
    public string ResonForReturn { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public List<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }
}

internal class ReturnSaleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSaleCreateCommand, Result<ReturnSaleRespons>>
{
    public async Task<Result<ReturnSaleRespons>> Handle(ReturnSaleCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.OrderDetails == null)
            return await Result<ReturnSaleRespons>.FailureAsync("يجب اضافة اصناف للفاتورة اولا!!!!");

        SaleOrder? sellorder = unitOfWork.Repository<SaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Item)
            .ThenInclude(x => x.ItemCategory)
            .Include(x => x.Customer)
            .FirstOrDefault(o => o.Id == request.ContractId);


        if(sellorder?.Customer == null || sellorder.Customer.Id == 0) return await Result<ReturnSaleRespons>
                .FailureAsync("لم يتم ايجاد الفاتورة");

        if(sellorder.IsReturned)
            return await Result<ReturnSaleRespons>.FailureAsync("تم استرجاع الفاتورة من قبل");


        List<OrderDetail> ReturnedOrderDetails = [];
        List<Maintenance> maintenances = [];
        List<CustomerMaintenance> custMaintenances = [];

        foreach(OrderDetailsDto orderDetailsDto in request.OrderDetails)
        {
            // Get Items
            Item? product = unitOfWork.Repository<Item>().GetById(orderDetailsDto.ItemId);
            //Fill Returned Order Details
            ReturnedOrderDetails.Add(new()
            {
                EntityId = Guid.CreateVersion7(),
                Item = product,
                Quantity = orderDetailsDto.Quantity,
                Price = orderDetailsDto.Price,
                Discount = orderDetailsDto.Discount,
                CreatedBy = request.CreatedBy,
                OrderId = request.ContractId,
                CreatedDate = DateTime.UtcNow,

            });

            // Mark Order as returned and fix old data
            OrderDetail? SalesDetail = sellorder.OrderDetails
            .First(x => x.ItemId == orderDetailsDto.ItemId);

            if(orderDetailsDto.Quantity > SalesDetail.Quantity)
                return await Result<ReturnSaleRespons>.FailureAsync("كمية المرتجع تجاوزت كمية البيع");

            if(SalesDetail.ItemId == orderDetailsDto.ItemId && orderDetailsDto.Quantity == SalesDetail.Quantity)
            {
                SalesDetail.IsReturned = true;
                sellorder.TotalPrice -= orderDetailsDto.Total;
                sellorder.TotalRemaining -= orderDetailsDto.Total;
                _ = unitOfWork.Repository<OrderDetail>().Update(SalesDetail);
                _ = unitOfWork.Repository<SaleOrder>().Update(sellorder);
            } else if(SalesDetail.ItemId == orderDetailsDto.ItemId && SalesDetail.Quantity > orderDetailsDto.Quantity)
            {
                SalesDetail.Quantity -= orderDetailsDto.Quantity;
                sellorder.TotalPrice -= orderDetailsDto.Total;
                sellorder.TotalRemaining -= orderDetailsDto.Total;
                _ = unitOfWork.Repository<OrderDetail>().Update(entity: SalesDetail);
                _ = unitOfWork.Repository<SaleOrder>().Update(sellorder);
            } else
            {
                SalesDetail.IsReturned = true;
                sellorder.TotalPrice -= orderDetailsDto.Total;
                sellorder.TotalRemaining -= orderDetailsDto.Total;
                _ = unitOfWork.Repository<OrderDetail>().Update(SalesDetail);
                _ = unitOfWork.Repository<SaleOrder>().Update(sellorder);
            }

            if(SalesDetail.Item.ItemCategory.FilterType != FilterType.None)
            {
                maintenances = [.. unitOfWork.Repository<Maintenance>().Entities
                    .Include(x => x.CustomerMaintenances)
                    .Where(x => x.OrderId == SalesDetail.Id && x.ItemId == SalesDetail.ItemId) ];
                maintenances.ForEach(x =>
                {
                    x.CustomerMaintenances?.ToList().ForEach(c =>
                    unitOfWork.Repository<CustomerMaintenance>().SoftDelete(c.Id));

                    unitOfWork.Repository<Maintenance>().SoftDelete(x.Id);
                });
            }

            product.Balance += orderDetailsDto.Quantity;
            product.UpdatedDate = DateTime.UtcNow;
            product.UpdatedBy = request.CreatedBy;
            _ = unitOfWork.Repository<Item>().UpdateAsync(product);
        }

        if(sellorder.InvoiceType == InvoiceType.Installment)
        {
            InstallmentedSaleOrder? toEdit = (InstallmentedSaleOrder)sellorder;

            unitOfWork.Repository<InstallmentedSaleOrder>().Update(toEdit);

            CustomerInstallment? customerInstallment = unitOfWork.Repository<CustomerInstallment>()
            .GetByName(x => x.CustomerId == sellorder.CustomerId);
            if(customerInstallment is not null && customerInstallment.Id != 0)
            {
                customerInstallment.Balance -= request.TotalPayed;
                customerInstallment.InstalmentValue -= toEdit.InstallmentValue;

                if(customerInstallment.Balance <= 0)
                {
                    customerInstallment.IsDeleted = true;
                    customerInstallment.Balance = 0;
                }
                CustomerInstallment? updated = unitOfWork.Repository<CustomerInstallment>().Update(customerInstallment);
            }
        } else
            unitOfWork.Repository<SaleOrder>().Update(sellorder);

        var emp = unitOfWork.Repository<Employee>().GetById(request.EmployeeId);
        ReturnSaleOrder? returnSale = new()
        {
            EntityId = Guid.CreateVersion7(),
            OrderDate = request.OrderDate,
            TotalPrice = request.TotalPrice,
            TotalDiscount = request.TotalDiscount,
            TotalPayed = request.TotalPayed,
            TotalRemaining = request.TotalRemaining,
            OrderType = OrderType.SellReturns,
            InvoiceType = InvoiceType.Cash,
            EmployeeId = request.EmployeeId,
            EmployeeGuid = emp.EntityId,
            Customer = sellorder.Customer,
            CustomerGuid = sellorder.CustomerGuid,
            ReasonForReturn = request.ResonForReturn,
            ContractId = request.ContractId,
            OrderDetails = ReturnedOrderDetails,
            CreatedBy = request.CreatedBy,
        };

        ReturnSaleOrder? addedOrder = await unitOfWork.Repository<ReturnSaleOrder>().AddAsync(returnSale);

        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<ReturnSaleRespons>.SuccessAsync((ReturnSaleRespons)addedOrder, "تم انشاء فاتورة مرتجع مبيعات بنجاح ...")
    : await Result<ReturnSaleRespons>.FailureAsync("فشل في انشاء فاتورة مبيعات!!!");
    }
}

