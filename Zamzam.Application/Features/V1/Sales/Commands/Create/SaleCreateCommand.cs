using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Features.V1.Customers.Commands.Create;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Common.Interfaces;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create;

public record SaleCreateCommand : IRequest<Result<SaleResponse>>
{
    public required CustomerDto Customer { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; } // Cash or Installment
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public int[]? SalesTeam { get; set; }
    public int EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }
}

internal class SaleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SaleCreateCommand, Result<SaleResponse>>
{
    public async Task<Result<SaleResponse>> Handle(SaleCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.OrderDetails == null)
            return Result<SaleResponse>.Failure("يجب اضافة اصناف للفاتورة اولا!!!!");
        //Customer
        Customer? customer = unitOfWork.Repository<Customer>().GetById(request.Customer.CustomerId);

        Village? village = new();
        if(customer != null && customer.Id > 0)
            village = unitOfWork.Repository<Village>().GetById(customer.VillageId);
        else if(request.Customer.VillageId > 0)
            village = unitOfWork.Repository<Village>().GetById(request.Customer.VillageId);
        else
            return Result<SaleResponse>.Failure("لم يتم العثور على القرية المحددة للعميل");


        var seller = unitOfWork.Repository<Employee>().GetById(request.EmployeeId);
        if(seller == null || seller.Id == 0)
            return Result<SaleResponse>.Failure("لم يتم العثور على الموظف المحدد للفاتورة");

        if(customer is null || customer.Id == 0)
        {
            customer = new()
            {
                EntityId = Guid.CreateVersion7(),
                Name = request.Customer.CustomerName,
                Phone1 = request.Customer.Phone1,
                Phone2 = request.Customer.Phone2,
                Address1 = request.Customer.Address1,
                Address2 = request.Customer.Address2,
                NationalCardId = request.Customer.NationalCardId,
                Notes = request.Customer.Notes,
                VillageId = request.Customer.VillageId,
                VillageGuid = request.Customer.VillageGuid != null ? request.Customer.VillageGuid : Guid.CreateVersion7(),
                CreatedBy = request.CreatedBy,
            };



            customer = unitOfWork.Repository<Customer>().Add(customer);
            customer.AddDomainEvent(new CreatedCustomerEvent(customer));
        }

        List<OrderDetail> details = [];
        List<Item> items = [];
        List<SalesTeam> team = [];
        Guid orderGuid = Guid.CreateVersion7();

        // Order Details
        foreach(OrderDetailsDto requestDetails in request.OrderDetails)
        {
            Item? product = unitOfWork.Repository<Item>().Entities
                .Include(x => x.ItemCategory)
                .FirstOrDefault(x => x.Id == requestDetails.ItemId);

            if(product == null)
                return await Result<SaleResponse>.FailureAsync($"لم يتم العثور على الصنف {requestDetails.ItemName}");

            details.Add(new()
            {
                EntityId = Guid.CreateVersion7(),
                OrderGuid = orderGuid,
                Item = product,
                ItemGuid = product.EntityId,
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
            unitOfWork.Repository<Item>().Update(product);
        }

        // Order
        IOrder? saleOrder = null;

        switch(request.InvoiceType)
        {
            case 0:
                {
                    saleOrder = new SaleOrder()
                    {
                        EntityId = orderGuid,
                        OrderDate = request.OrderDate,
                        TotalPrice = request.TotalPrice,
                        TotalDiscount = request.TotalDiscount,
                        TotalPayed = request.TotalPayed,
                        TotalRemaining = request.TotalRemaining,
                        OrderType = OrderType.Sell,
                        InvoiceType = InvoiceType.Cash,
                        EmployeeId = request.EmployeeId,
                        EmployeeGuid = seller.EntityId,
                        Customer = customer,
                        CustomerGuid = customer.EntityId,
                        OrderDetails = details,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,

                    };
                    SaleOrder? addedOrder = unitOfWork.Repository<SaleOrder>().Add((SaleOrder)saleOrder);
                    addedOrder.AddDomainEvent(new SaleCreatedEvent(addedOrder));

                    if(request.SalesTeam?.Length > 0)
                    {
                        foreach(var emplo in request.SalesTeam)
                        {
                            var employee = unitOfWork.Repository<Employee>().GetById(emplo);
                            team.Add(new SalesTeam()
                            {
                                EmployeeId = emplo,
                                EmployeeGuid = employee != null ? employee.EntityId : Guid.Empty,
                                OrderGuid = addedOrder.EntityId,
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
                        EntityId = orderGuid,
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
                        EmployeeGuid = seller.EntityId,
                        Customer = customer,
                        CustomerGuid = customer.EntityId,
                        OrderDetails = details,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,
                    };

                    var addedOrder = unitOfWork.Repository<InstallmentedSaleOrder>()
                    .Add((InstallmentedSaleOrder)saleOrder);
                    addedOrder.AddDomainEvent(new SaleCreatedEvent(addedOrder));


                    if(request.SalesTeam?.Length > 0)
                    {
                        foreach(var employ in request.SalesTeam)
                        {
                            var employee = unitOfWork.Repository<Employee>().GetById(employ);
                            team.Add(new SalesTeam()
                            {
                                EmployeeId = employ,
                                EmployeeGuid = employee != null ? employee.EntityId : Guid.Empty,
                                Order = addedOrder,
                                OrderGuid = orderGuid,
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.Now
                            });

                        }
                        unitOfWork.Repository<SalesTeam>().AddRang(team);
                    }
                    // CustomerInstallment Table
                    CustomerInstallment? installment = await unitOfWork.Repository<CustomerInstallment>().GetByIdAsync(customer.Id);
                    List<ProductInstallment> productInstallments = [];


                    if(installment != null && installment.CustomerId > 0)
                    {
                        installment.Balance += saleOrder.TotalRemaining;
                        installment.InstalmentValue += request.InstallmentValue;
                        installment.IsFinished = false;
                        installment.UpdatedBy = request.CreatedBy;
                        installment.UpdatedDate = DateTime.Now;
                        await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(installment);
                    } else
                    {
                        var newInstallment = new CustomerInstallment()
                        {
                            EntityId = Guid.CreateVersion7(),
                            Customer = customer,
                            CustomerGuid = customer.EntityId,
                            OrderID = orderGuid,
                            LastPayment = request.OrderDate,
                            ProductInstallments = productInstallments,
                            Balance = saleOrder.TotalRemaining,
                            InstalmentValue = request.InstallmentValue,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                        };

                        installment = newInstallment;
                        CustomerInstallment? savedCustomerInstallment = await unitOfWork.Repository<CustomerInstallment>().AddAsync(installment);
                    }

                    foreach(OrderDetail od in details)
                    {
                        ProductInstallment productInstallment = new()
                        {
                            EntityId = Guid.CreateVersion7(),
                            CustomerInstallment = installment,
                            InstalmentValue = od.Item.InstallmentValue > 0 ? od.Item.InstallmentValue : (request.InstallmentValue / request.OrderDetails.Count),
                            Balance = od.NetPrice,
                            PayedOn = request.OrderDate,
                            OrderId = orderGuid,
                            ProductId = od.Item.EntityId,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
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
                if(od.Item.ItemCategory.FilterType != FilterType.None)
                {
                    maintenances.Add(new Maintenance
                    {
                        EntityId = Guid.CreateVersion7(),
                        CustomerGuid = customer.EntityId,
                        OrderDetails = od,
                        OrderGuid = od.OrderGuid,
                        Item = od.Item,
                        ItemGuid = od.ItemGuid,
                        Customer = customer,
                        CreatedBy = od.CreatedBy,
                        CreatedDate = DateTime.Now,
                    });
                }
            });


        if(maintenances.Count != 0)
        {
            maintenances.ForEach(mn =>
            {
                List<FilterCandle>? candles = [.. unitOfWork.Repository<FilterCandle>().Entities
                    .Include(x => x.Candle)
                    .Where(x => x.FilterId == mn.ItemId)];

                candles.ForEach(x =>
                {
                    customerMaintenances.Add(new CustomerMaintenance()
                    {
                        EntityId = Guid.CreateVersion7(),
                        MaintenanceGuid = mn.EntityId,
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
        if(collector == null || collector.CollectorId == 0)
        {
            var col = unitOfWork.Repository<Employee>().Entities.FirstOrDefault(x => x.Id == 64);
            await unitOfWork.Repository<CollectorVillage>().AddAsync(new CollectorVillage
            {
                EntityId = Guid.CreateVersion7(),
                VillageId = customer.VillageId,
                VillageGuid = customer.VillageGuid,
                CollectorId = 64,
                CollectorGuid = col != null ? col.EntityId : Guid.Empty,
            });
        }

        using(IDbTransaction transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.ReadCommitted))
        {
            try
            {
                int count = await unitOfWork.Save(cancellationToken);
                return count > 0 ? Result<SaleResponse>.Success(new SaleResponse(), "تم انشاء فاتورة مبيعات بنجاح ....")
                    : Result<SaleResponse>.Failure("فشل في انشاء فاتورة مبيعات!!!");
            } catch(Exception e)
            {
                transaction.Rollback();

                return Result<SaleResponse>.Failure(e.Message);
            } finally
            {
                await unitOfWork.CommitTransactionAsync();
            }

        }

    }
}