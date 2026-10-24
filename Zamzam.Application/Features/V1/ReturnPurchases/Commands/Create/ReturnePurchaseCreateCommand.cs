using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.ReturnPurchases.Commands.Create;

public record ReturnePurchaseCreateCommand : IRequest<Result<ReturnePurchaseResponse>>
{
    public int PurchaseId { get; set; }
    public int SuppInvID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; }
    public string ResonForReturn { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public int SupplierId { get; set; }
    public List<OrderDetailsDto>? Details { get; set; }
    public string? CreatedBy { get; set; }

}

internal class ReturnePurchaseCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnePurchaseCreateCommand, Result<ReturnePurchaseResponse>>
{
    public async Task<Result<ReturnePurchaseResponse>> Handle(ReturnePurchaseCreateCommand request, CancellationToken cancellationToken)
    {
        /*التحقق من اختيار فاتورة مشتريات*/
        PurchaseOrder? purchase = unitOfWork.Repository<PurchaseOrder>().Entities
            .Include(x => x.OrderDetails)
            .SingleOrDefault(x => x.Id == request.PurchaseId && x.IsDeleted == false);
        if(purchase == null) return await Result<ReturnePurchaseResponse>.FailureAsync("يجب اختيار فاتورة مشتريات");

        /*التحقق من وجود اصناف بالفاتورة*/
        if(request.Details?.Count <= 0) return await Result<ReturnePurchaseResponse>.FailureAsync("يجب اضافة اصناف للفاتورة");

        /*التحقق من وجود اصناف متواجدة بفاتورة المشتريات المختارة وليست اصناف اخرى*/
        bool passed = true;

        var orderDetails = purchase.OrderDetails.Where(s => s.IsDeleted == false).ToList();
        foreach(var orderDetailsDto in orderDetails)
        {
            var detail = request.Details?.FirstOrDefault(x => x.ItemId == orderDetailsDto.ItemId &&
            x.OrderId == orderDetailsDto.OrderId);
            if(detail == null)
            {
                passed = false;
                break;
            }
        }

        if(!passed) return await Result<ReturnePurchaseResponse>.FailureAsync("الصنف غير متواجد في فاتورة المشتريات");

        //---------------------------------------
        List<OrderDetail> details = [];
        List<Item> items = [];
        Supplier? supp = await unitOfWork.Repository<Supplier>().GetByIdAsync(request.SupplierId);
        foreach(OrderDetailsDto requestDetails in request.Details!)
        {
            Item? product = await unitOfWork.Repository<Item>().GetByIdAsync(requestDetails.ItemId);
            if(product == null)
                return await Result<ReturnePurchaseResponse>.FailureAsync($"لم يتم العثور على صنف");
            OrderDetail? detail = new()
            {
                EntityId = Guid.CreateVersion7(),
                Item = product,
                Price = requestDetails.Price,
                Quantity = requestDetails.Quantity,
                Discount = requestDetails.Discount,
                CreatedBy = request.CreatedBy
            };


            product.Balance -= requestDetails.Quantity;
            product.UpdatedDate = DateTime.UtcNow;
            product.UpdatedBy = request.CreatedBy;
            items.Add(product);
            details.Add(detail);
        }
        /*-------------------------تحميل فاتورة مرتجعات المشتريات-----------------------------------*/
        ReturnPurchaseOrder rePurchase = new()
        {
            EntityId = Guid.CreateVersion7(),
            Purchase = purchase,
            PurchaseGuid = purchase.EntityId,
            Supplier = supp,
            SupplierGuid = supp != null ? supp.EntityId : Guid.Empty,
            InvoiceNumber = request.SuppInvID,
            ReasonForReturn = request.ResonForReturn,
            OrderDate = request.OrderDate,
            TotalPrice = request.TotalPrice,
            TotalDiscount = request.TotalDiscount,
            TotalPayed = request.TotalPayed,
            TotalRemaining = request.TotalRemaining,
            OrderType = OrderType.PurchasReturns,
            InvoiceType = request.InvoiceType == 0 ? InvoiceType.Cash : InvoiceType.Installment,
            EmployeeId = request.EmployeeId,
            OrderDetails = [.. details],
            CreatedBy = request.CreatedBy,
        };
        /*---------------------حفظ عملية مرتجع مشتريات في جدول عمليات مرتجع مشتريات من مورد------------------------------------*/
        SupplierOperations? supOperatin = new()
        {
            EntityId = Guid.CreateVersion7(),
            Order = purchase,
            Supplier = supp,
            OperationDate = DateTime.Now,
            OperationType = rePurchase.InvoiceType == InvoiceType.Installment ? OperationType.Credit : OperationType.Debit,
            CreatedBy = rePurchase.CreatedBy,
            Value = rePurchase.TotalRemaining,
            OldBalance = supp.Balance,
            NewBalance = supp.Balance - rePurchase.TotalRemaining,
            CreatedDate = DateTime.Now,
        };
        SupplierOperations? op = await unitOfWork.Repository<SupplierOperations>().AddAsync(supOperatin);
        /*---------------------------------------------------------------*/
        /*------------اثبات عملية البيع بالاجل وتحميلها للمورد--------------*/
        if(request.InvoiceType == 1)
        {
            if(supp != null)
            {
                supp.Balance = supOperatin.NewBalance;
                Supplier? updatedSupp = await unitOfWork.Repository<Supplier>().UpdateAsync(supp);
            }
        }
        /*---------------------------------------------------------------*/
        rePurchase.AddDomainEvent(new ReturnPurchasesCreatedEvent(rePurchase));
        items.ForEach(x => unitOfWork.Repository<Item>().UpdateAsync(x));

        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<ReturnePurchaseResponse>.SuccessAsync(new ReturnePurchaseResponse(), "تم انشاء فاتورة مرتجعات مشتريات بنجاح")
            : await Result<ReturnePurchaseResponse>.FailureAsync("فشل في انشاء فاتورة مرتجعات مشتريات");
    }
}
