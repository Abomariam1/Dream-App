using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Commands.Update
{
    public record SaleOrderUpdateCommand : IRequest<Result<SaleResponse>>
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now.Date;
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPayed { get; set; } // اجمالي المدفوع
        public decimal TotalRemaining { get; set; } // اجمالي المتبقي
        public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
        public int[] SalesTeam { get; set; } = [];
        public int EmployeeId { get; set; }
        public string? UpdatedBy { get; set; }
    }
    internal class SaleOrderUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SaleOrderUpdateCommand, Result<SaleResponse>>
    {
        public async Task<Result<SaleResponse>> Handle(SaleOrderUpdateCommand request, CancellationToken cancellationToken)
        {
            if(await unitOfWork.Repository<Order>().Entities
                .Include("OrderDetails")
                .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken: cancellationToken) is not SaleOrder oldOrder)
                return Result<SaleResponse>.Failure("لم يتم العثور على الفاتورة");

            List<OrderDetail> rqOrderDetails = [];

            foreach(var rq in request.OrderDetails!)
            {
                OrderDetail detail = new()
                {
                    OrderId = request.OrderId,
                    ItemId = rq.ItemId,
                    Price = rq.Price,
                    Quantity = rq.Quantity,
                    Discount = rq.Discount,
                    CreatedBy = rq.CreatedBy,
                };
                rqOrderDetails.Add(detail);
            }

            OrderDetalsCommand? orderDetailCommand = new(rqOrderDetails, unitOfWork);


            oldOrder.OrderDate = request.OrderDate;
            oldOrder.TotalPrice = request.TotalPrice;
            oldOrder.TotalDiscount = request.TotalDiscount;
            oldOrder.EmployeeId = request.EmployeeId;
            oldOrder.UpdatedBy = request.UpdatedBy;

            await orderDetailCommand.UpdateSell();

            var updated = await unitOfWork.Repository<SaleOrder>().UpdateAsync(oldOrder);

            var team = await unitOfWork.Repository<SalesTeam>().GetListByCriteriaAsync(x => x.OrderId == updated.Id);
            if(team != null)
                foreach(var emp in team)
                    await unitOfWork.Repository<SalesTeam>().HardDeleteAsync(emp.Id);
            for(int i = 0; i < request.SalesTeam.Length; i++)
            {
                var newTeam = new SalesTeam()
                {
                    Order = updated,
                    EmployeeId = request.SalesTeam[i]
                };
                await unitOfWork.Repository<SalesTeam>().AddAsync(newTeam);
            }
            if(oldOrder.InvoiceType == InvoiceType.Installment)
            {
                CustomerInstallment? custInst = await unitOfWork.Repository<CustomerInstallment>().Entities
                    .FirstOrDefaultAsync(x => x.CustomerId == oldOrder.CustomerId, cancellationToken);
                if(custInst is not null)
                {
                    custInst.Balance += request.TotalRemaining - custInst.Balance;
                    _ = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(custInst);
                } else
                {

                }
            }


            var count = await unitOfWork.Save(cancellationToken);
            return count > 0 ? await Result<SaleResponse>.SuccessAsync("تم تعديل الفاتورة...")
                : await Result<SaleResponse>.FailureAsync(message: "فشل في تعديل الفاتورة");
        }
    }
}
