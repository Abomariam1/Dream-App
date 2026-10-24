using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentSaleOrders.Commands.Update;

public record InstallmentSaleOrderUpdateComman : IRequest<Result<SaleResponse>>
{
    public int OrderId { get; set; }
    public required DateTime OrderDate { get; set; } = DateTime.Now;
    public required decimal TotalPrice { get; set; }
    public required decimal TotalDiscount { get; set; }
    public required decimal TotalPayed { get; set; } // اجمالي المدفوع
    public required decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public decimal InstallmentValue { get; set; } = decimal.Zero;
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime? EndOfInstallmentDate { get; set; } = DateTime.Now.AddMonths(10);
    public int EmployeeId { get; set; }
    public List<OrderDetailsDto>? OrderDetails { get; set; }
    public int[] SalesTeam { get; set; } = [];
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
public class InstallmentSaleOrderUpdateCommanHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentSaleOrderUpdateComman, Result<SaleResponse>>
{
    public async Task<Result<SaleResponse>> Handle(InstallmentSaleOrderUpdateComman request, CancellationToken cancellationToken)
    {
        //------تعديل الفاتورة -------
        if(request.OrderId == 0)
            return await Result<SaleResponse>.FailureAsync("برجاء اختيار الفاتورة للتعديل");
        InstallmentedSaleOrder? oldOrder = await unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .Where(o => o.Id == request.OrderId)
            .SingleOrDefaultAsync(cancellationToken: cancellationToken);
        if(oldOrder == null)
            return await Result<SaleResponse>.FailureAsync("لم يتم ايجاد الفاتورة");
        var balancDif = request.TotalRemaining - oldOrder.TotalRemaining;
        oldOrder.OrderDate = request.OrderDate;
        oldOrder.TotalPrice = request.TotalPrice;
        oldOrder.TotalDiscount = request.TotalDiscount;
        oldOrder.TotalPayed = request.TotalPayed;
        oldOrder.TotalRemaining = request.TotalRemaining;
        oldOrder.InstallmentValue = request.InstallmentValue;
        oldOrder.InstallmentPeriodInMonths = request.InstallmentPeriodInMonths;
        oldOrder.EmployeeId = request.EmployeeId;
        oldOrder.UpdatedBy = request.UpdatedBy;
        oldOrder.UpdatedDate = DateTime.Now.ToLocalTime();

        List<OrderDetail> orderDetails = [];

        foreach(var detail in request.OrderDetails!)
        {
            OrderDetail orderDetail = new()
            {
                OrderId = oldOrder.OrderDetails.FirstOrDefault()!.OrderId,
                ItemId = detail.ItemId,
                Quantity = detail.Quantity,
                Price = detail.Price,
                CreatedBy = detail.CreatedBy,
            };
            orderDetails.Add(orderDetail);
        }

        OrderDetalsCommand? Detail = new(orderDetails, unitOfWork);
        await Detail.UpdateSell();

        InstallmentedSaleOrder? addedOrder = await unitOfWork.Repository<InstallmentedSaleOrder>().UpdateAsync(oldOrder);

        addedOrder.AddDomainEvent(new InstallmetSaleOrderUpdatedEvent(oldOrder));

        var customerInstalmment = await unitOfWork.Repository<CustomerInstallment>()
            .GetByNameAsync(x => x.CustomerId == oldOrder.CustomerId);

        customerInstalmment.Balance -= balancDif;
        customerInstalmment.InstalmentValue = addedOrder.InstallmentValue;
        //customerInstalmment.InstalmentValue -= oldOrder.InstallmentValue;
        //customerInstalmment.Balance += addedOrder.TotalRemaining;

        var updated = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(customerInstalmment);

        var count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<SaleResponse>.SuccessAsync("تم تعديل الفاتورة بنجاح")
            : await Result<SaleResponse>.FailureAsync("فشل في تعديل الفاتورة.....");
    }
}
