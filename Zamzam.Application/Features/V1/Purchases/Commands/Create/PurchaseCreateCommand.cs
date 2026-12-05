using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Purchases.Commands.Create;

public record PurchaseCreateCommand : IRequest<Result<PurchaseDto>>
{
    public int SuppInvID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid SupplierId { get; set; }
    public List<OrderDetailsDto>? Details { get; set; }
    public Guid? CreatedBy { get; set; }
}

internal record PurchaseCreateCommandHndler : IRequestHandler<PurchaseCreateCommand, Result<PurchaseDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public PurchaseCreateCommandHndler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PurchaseDto>> Handle(PurchaseCreateCommand request, CancellationToken cancellationToken)
    {

        /*----------------التحقق من عدم تكرار فاتورة المورد----------------------------------*/
        var inv = await _unitOfWork.Repository<PurchaseOrder>().GetByNameAsync(x => x.InvoiceNumber == request.SuppInvID);
        if(inv != null && inv.Id > Guid.Empty) return await Result<PurchaseDto>.FailureAsync("هذه الفاتورة مسجلة من قبل");
        /*---------------------------------------------------------------*/

        /*----------------التحقق من ادخال المسئول عن الشراء----------------------------------*/

        if(request.EmployeeId <= Guid.Empty) return await Result<PurchaseDto>.FailureAsync("يجب ادخال مسؤول المشتريات");
        /*---------------------------------------------------------------*/

        /****************التاكد من وجود اصناف في الفاتورة****************************/
        if(request.Details!.Count <= 0) return await Result<PurchaseDto>.FailureAsync("لا توجد اصناف في الفاتورة");
        /*---------------------------------------------       --------------------------*/

        /*-----------------------التحقق من ان الفاتورة كاش وليس هناك باقي-------------------------*/
        if(request.InvoiceType == 0 && request.TotalRemaining > 0)
            return await Result<PurchaseDto>.FailureAsync("الفاتورة كاش لا يجب ان يكون هناك باقي");
        /*------------------------------------------------------------------------------*/

        /*--------------------------تحميل تفاصيل الاصناف المشتراة--------------------------------*/
        List<OrderDetail> details = [];
        List<Product> products = [];
        Guid orderGuid = Guid.CreateVersion7();
        foreach(OrderDetailsDto requstDetails in request.Details!)
        {
            Product? product = await _unitOfWork.Repository<Product>().GetByIdAsync(requstDetails.ProductId);
            if(product == null)
                return await Result<PurchaseDto>.FailureAsync($"لم يتم العثور على صنف");
            OrderDetail? detail = new()
            {
                Id = Guid.CreateVersion7(),
                OrderId = orderGuid,
                ProductId = requstDetails.ProductId,
                Price = requstDetails.Price,
                Quantity = requstDetails.Quantity,
                Discount = requstDetails.Discount,
                CreatedBy = requstDetails.CreatedBy
            };
            product.Balance += requstDetails.Quantity;
            product.UpdatedDate = DateTime.UtcNow;
            product.UpdatedBy = request.CreatedBy;
            products.Add(product);
            details.Add(detail);
        }
        /*---------------------------------------------------------------*/

        /*-------------------------تحميل فاتورة المشتريات-----------------------------------*/
        Supplier? supp = await _unitOfWork.Repository<Supplier>().GetByIdAsync(request.SupplierId);
        var emp = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
        PurchaseOrder purchase = new()
        {
            Id = orderGuid,
            SupplierId = supp.Id,
            InvoiceNumber = request.SuppInvID,
            OrderDate = request.OrderDate,
            InvoiceType = request.InvoiceType == 0 ? InvoiceType.Cash : InvoiceType.Installment,
            TotalPrice = request.TotalPrice,
            TotalDiscount = request.TotalDiscount,
            TotalPayed = request.TotalPayed,
            TotalRemaining = request.TotalRemaining,
            OrderType = OrderType.Purchase,
            OrderDetails = details,
            EmployeeId = emp.Id,
            CreatedBy = request.CreatedBy,

        };
        PurchaseOrder? order = await _unitOfWork.Repository<PurchaseOrder>().AddAsync(purchase);
        /*---------------------------------------------------------------*/

        /*---------------------حفظ عملية شراء في جدول عمليات شراء من مورد------------------------------------*/
        SupplierOperations? operatin = new()
        {
            Id = Guid.CreateVersion7(),
            Order = order,
            Supplier = supp,
            OperationDate = DateTime.Now,
            OperationType = order.InvoiceType == InvoiceType.Installment ? OperationType.Credit : OperationType.Debit,
            CreatedBy = order.CreatedBy,
            Value = order.TotalRemaining,
            OldBalance = supp.Balance,
            NewBalance = supp.Balance + order.TotalRemaining,
        };
        /*---------------------------------------------------------------*/

        /*------------اثبات عملية البيع بالاجل وتحميلها للمورد--------------*/
        if(request.InvoiceType == 1)
        {
            if(supp != null)
            {
                supp.Balance = operatin.NewBalance;
                Supplier? updatedSupp = await _unitOfWork.Repository<Supplier>().UpdateAsync(supp);
            }
        }
        SupplierOperations? op = await _unitOfWork.Repository<SupplierOperations>().AddAsync(operatin);
        /*---------------------------------------------------------------*/

        order.AddDomainEvent(new PurchaseCreatedEvent(purchase));
        products.ForEach(x =>
        {
            x.UpdatedBy = request.CreatedBy;
            x.UpdatedDate = DateTime.Now;
            _unitOfWork.Repository<Product>().UpdateAsync(x);
        });

        int count = await _unitOfWork.Save(cancellationToken);


        return count > 0 ? await Result<PurchaseDto>.SuccessAsync((PurchaseDto)purchase, "تم اضافة فاتورة الشراء بنجاح")
            : await Result<PurchaseDto>.FailureAsync("فشل في انشاء فاتورة شراء");
    }
}
