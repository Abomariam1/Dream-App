using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Features.V1.Customers.Commands.Create;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Common.Interfaces;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dream.Application.Features.V1.Sales.Commands.Create;

public record SaleCreateCommand : IRequest<Result<SaleResponse>>
{
    public CustomerDto Customer { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; } // Cash or Installment
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public Guid[]? SalesTeam { get; set; }
    public Guid EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public Guid? CreatedBy { get; set; }
}

internal class SaleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SaleCreateCommand, Result<SaleResponse>>
{
    public async Task<Result<SaleResponse>> Handle(SaleCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.OrderDetails?.Count == 0)
            return Result<SaleResponse>.Failure("يجب اضافة اصناف للفاتورة اولا!!!!");
        //Customer
        Customer? customer = new();
        if (request.Customer.CustomerId == Guid.Empty)
        {

            customer = new()
            {
                Id = Guid.CreateVersion7(),
                Name = request.Customer.CustomerName,
                Phone1 = request.Customer.Phone1,
                Phone2 = request.Customer.Phone2,
                Address1 = request.Customer.Address1,
                Address2 = request.Customer.Address2,
                NationalCardId = request.Customer.NationalCardId,
                Notes = request.Customer.Notes,
                VillageId = request.Customer.VillageId,
                CreatedBy = request.CreatedBy,
            };
            customer = unitOfWork.Repository<Customer>().Add(customer);
            customer.AddDomainEvent(new CreatedCustomerEvent(customer));

        }
        else
            customer = unitOfWork.Repository<Customer>().GetById(request.Customer.CustomerId);

        Village? village = new();
        if (request.Customer.VillageId != Guid.Empty)
            village = unitOfWork.Repository<Village>().GetById(request.Customer.VillageId);
        else
            return Result<SaleResponse>.Failure("يجب اختيار القرية للعميل اولا!!!!");

        if (request.EmployeeId == Guid.Empty)
            return Result<SaleResponse>.Failure("يجب اختيار الموظف المحدد للفاتورة");

        var seller = unitOfWork.Repository<Employee>().GetById(request.EmployeeId);

        List<OrderDetail> details = [];
        List<Product> items = [];
        List<SalesTeam> team = [];
        Guid orderGuid = Guid.CreateVersion7();

        // Order Details
        foreach (OrderDetailsDto requestDetails in request.OrderDetails!)
        {
            Product? product = unitOfWork.Repository<Product>().Entities
                .Include(x => x.ProductCategory)
                .FirstOrDefault(x => x.Id == requestDetails.ProductId);

            if (product == null)
                return await Result<SaleResponse>.FailureAsync($"لم يتم العثور على الصنف {requestDetails.ProductName}");

            details.Add(new()
            {
                Id = Guid.CreateVersion7(),
                Product = product,
                Quantity = requestDetails.Quantity,
                Price = requestDetails.Price,
                Discount = requestDetails.Discount,
                Payed = requestDetails.Payed,
                NetPrice = (requestDetails.Quantity * requestDetails.Price) - requestDetails.Discount - requestDetails.Payed,
                CreatedBy = request.CreatedBy,
                CreatedDate = DateTime.Now,

            });

            // Update Items Balance

            product.Balance -= requestDetails.Quantity;
            product.UpdatedDate = DateTime.Now;
            product.UpdatedBy = request.CreatedBy;
            unitOfWork.Repository<Product>().Update(product);
        }

        // Order
        IOrder? saleOrder = null;

        switch (request.InvoiceType)
        {
            case 0:
                {
                    saleOrder = new SaleOrder()
                    {
                        Id = orderGuid,
                        OrderDate = request.OrderDate,
                        TotalPrice = request.TotalPrice,
                        TotalDiscount = request.TotalDiscount,
                        TotalPayed = request.TotalPayed,
                        TotalRemaining = request.TotalRemaining,
                        OrderType = OrderType.Sell,
                        InvoiceType = InvoiceType.Cash,
                        EmployeeId = request.EmployeeId,
                        Customer = customer,
                        OrderDetails = details,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,

                    };
                    SaleOrder? addedOrder = unitOfWork.Repository<SaleOrder>().Add((SaleOrder)saleOrder);
                    addedOrder.AddDomainEvent(new SaleCreatedEvent(addedOrder));

                    if (request.SalesTeam?.Length > 0)
                    {
                        foreach (var emplo in request.SalesTeam)
                        {
                            var employee = unitOfWork.Repository<Employee>().GetById(emplo);
                            team.Add(new SalesTeam()
                            {
                                EmployeeId = emplo,
                                Order = addedOrder,
                                OrderId = addedOrder.Id,
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.Now,
                            });
                        }
                        unitOfWork.Repository<SalesTeam>().AddRang(team);
                    }
                    break;
                }
            case 1:
                {
                    saleOrder = new InstallmentedSaleOrder()
                    {
                        Id = orderGuid,
                        OrderDate = request.OrderDate,
                        TotalPrice = request.TotalPrice,
                        TotalDiscount = request.TotalDiscount,
                        TotalPayed = request.TotalPayed,
                        TotalRemaining = request.TotalRemaining,
                        OrderType = OrderType.Sell,
                        InvoiceType = InvoiceType.Installment,
                        InstallmentValue = request.InstallmentValue,
                        InstallmentPeriodInMonths = request.InstallmentPeriodInMonths,
                        EndOfInstallmentDate = request.OrderDate.AddMonths(request.InstallmentPeriodInMonths),
                        EmployeeId = request.EmployeeId,
                        Customer = customer,
                        OrderDetails = details,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };

                    var addedOrder = unitOfWork.Repository<InstallmentedSaleOrder>()
                    .Add((InstallmentedSaleOrder)saleOrder);
                    addedOrder.AddDomainEvent(new SaleCreatedEvent(addedOrder));


                    if (request.SalesTeam?.Length > 0)
                    {
                        foreach (var employ in request.SalesTeam)
                        {
                            var employee = unitOfWork.Repository<Employee>().GetById(employ);
                            team.Add(new SalesTeam()
                            {
                                EmployeeId = employ,
                                Order = addedOrder,
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.Now
                            });

                        }
                        unitOfWork.Repository<SalesTeam>().AddRang(team);
                    }
                    // CustomerInstallment Table
                    CustomerInstallment? CustomerInstallment = await unitOfWork.Repository<CustomerInstallment>().GetByIdAsync(customer.Id);
                    List<ProductInstallment> productInstallments = [];


                    if (CustomerInstallment != null && CustomerInstallment.CustomerId != Guid.Empty)
                    {
                        CustomerInstallment.Balance += saleOrder.TotalRemaining;
                        CustomerInstallment.InstalmentValue += request.InstallmentValue;
                        CustomerInstallment.IsFinished = false;
                        CustomerInstallment.UpdatedBy = request.CreatedBy;
                        CustomerInstallment.UpdatedDate = DateTime.Now;
                        await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(CustomerInstallment);
                    }
                    else
                    {
                        var newInstallment = new CustomerInstallment()
                        {
                            Id = Guid.CreateVersion7(),
                            Customer = customer,
                            OrderID = orderGuid,
                            LastPayment = request.OrderDate,
                            ProductInstallments = productInstallments,
                            Balance = saleOrder.TotalRemaining,
                            InstalmentValue = request.InstallmentValue,

                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };

                        CustomerInstallment = newInstallment;
                        CustomerInstallment? savedCustomerInstallment = await unitOfWork.Repository<CustomerInstallment>().AddAsync(CustomerInstallment);
                    }

                    foreach (OrderDetail od in details)
                    {
                        ProductInstallment productInstallment = new()
                        {
                            Id = Guid.CreateVersion7(),
                            CustomerInstallment = CustomerInstallment,
                            InstalmentValue = request.InstallmentValue,  //od.Quantity == 1 ? od.Product.InstallmentValue : (request.InstallmentValue * od.Quantity),
                            Balance = od.NetPrice,
                            PayedOn = request.OrderDate,
                            OrderId = orderGuid,
                            ProductId = od.ProductId,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,

                        };
                        productInstallments.Add(productInstallment);
                    }
                    await unitOfWork.Repository<ProductInstallment>().AddRangAsync(productInstallments);

                    break;
                }
        }

        List<Maintenance> maintenances = [];
        List<CustomerMaintenance> customerMaintenances = [];

        details.ForEach(od =>
            {
                if (od.Product.ProductCategory.FilterType != FilterType.None)
                {
                    maintenances.Add(new Maintenance
                    {
                        Id = Guid.CreateVersion7(),
                        OrderDetails = od,
                        Product = od.Product,
                        Customer = customer,
                        CreatedBy = od.CreatedBy,
                        CreatedDate = DateTime.Now,
                    });
                }
            });


        if (maintenances.Count != 0)
        {
            maintenances.ForEach(mn =>
            {
                List<FilterCandle>? candles = [.. unitOfWork.Repository<FilterCandle>().Entities
                    .Include(x => x.Candle)
                    .Where(x => x.FilterId == mn.ProductId)];

                candles.ForEach(x =>
                {
                    customerMaintenances.Add(new CustomerMaintenance()
                    {
                        Id = Guid.CreateVersion7(),
                        Maintenance = mn,
                        CandelType = x.Candle.CandelType,
                        LastDate = request.OrderDate,
                        NextDate = request.OrderDate.AddMonths(x.Candle.LifeExpectancy),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,
                    });
                });
            });
            await unitOfWork.Repository<Maintenance>().AddRangAsync(maintenances);
        }
        await unitOfWork.Repository<CustomerMaintenance>().AddRangAsync(customerMaintenances);

        var collector = unitOfWork.Repository<CollectorVillage>().Entities
            .FirstOrDefault(x => x.VillageId == customer.VillageId);
        if (collector == null || collector.CollectorId == Guid.Empty)
        {
            var col = unitOfWork.Repository<Employee>().Entities.FirstOrDefault(x => x.Name == "المحصل الافتراضي");
            await unitOfWork.Repository<CollectorVillage>().AddAsync(new CollectorVillage
            {
                Id = Guid.CreateVersion7(),
                VillageId = customer.VillageId,
                CollectorId = col?.Id ?? Guid.Empty,
            });
        }

        using (IDbTransaction transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.ReadCommitted))
        {
            try
            {
                int count = await unitOfWork.Save(cancellationToken);
                return count > 0 ? Result<SaleResponse>.Success(new SaleResponse(), "تم انشاء فاتورة مبيعات بنجاح ....")
                    : Result<SaleResponse>.Failure("فشل في انشاء فاتورة مبيعات!!!");
            }
            catch (Exception e)
            {
                transaction.Rollback();

                return Result<SaleResponse>.Failure(e.Message);
            }
            finally
            {
                await unitOfWork.CommitTransactionAsync();
            }

        }

    }
}