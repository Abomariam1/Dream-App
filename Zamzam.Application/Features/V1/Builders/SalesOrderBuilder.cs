using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Common.Interfaces;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Application.Features.V1.Builders;

public class SalesOrderBuilder
{
    private readonly IUnitOfWork _unitOfWork;
    private SalesOrderOptions _salesOrderOptions = new();
    //private Customer _customer = new();
    private IEnumerable<OrderDetailsDto> _orderDetails = [];
    private IOrder _salesOrder;
    private List<Maintenance> _maintenances = [];

    public SalesOrderBuilder(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SalesOrderBuilder> AddInvoice(Action<SalesOrderOptions> salesOrderOptions)
    {
        salesOrderOptions(_salesOrderOptions);
        OrderInvoiceType(_salesOrderOptions.InvoiceType);
        await AddCustomerInstallment(_salesOrderOptions.InvoiceType == InvoiceType.Installment);

        return this;
    }

    public async Task<SalesOrderBuilder> ForCustomer(CustomerDto customer)
    {
        var cust = await _unitOfWork.Repository<Customer>().GetByIdAsync(customer.CustomerId);
        if(cust == null || cust.Id == 0)
        {
            cust = new Customer()
            {
                Name = customer.CustomerName,
                Phone1 = customer.Phone1,
                Phone2 = customer.Phone2,
                Address1 = customer.Address1,
                Address2 = customer.Address2,
                NationalCardId = customer.NationalCardId,
                Notes = customer.Notes,
                IsProplem = false,
                VillageId = customer.VillageId,
                CreatedBy = _salesOrderOptions.CreatedBy,
            };
        }
        //_customer = cust;
        return this;
    }

    public async Task<SalesOrderBuilder> WithOrderDetails(ICollection<OrderDetailsDto> orderDetails)
    {
        _salesOrder.OrderDetails = [];
        ICollection<OrderDetail> orderDetailsList = []; // Corrected initialization
        foreach(var orderDetail in orderDetails)
        {
            var item = await _unitOfWork.Repository<Item>().Entities
                .Include(x => x.ItemCategory)
                .FirstOrDefaultAsync(x => x.Id == orderDetail.ItemId)
                       ?? throw new InvalidOperationException($"Item with ID {orderDetail.ItemId} not found.");
            var orderDetailEntity = new OrderDetail
            {
                Item = item,
                Quantity = orderDetail.Quantity,
                Price = orderDetail.Price,
                Discount = orderDetail.Discount,
                TotalPrice = orderDetail.Total,
                CreatedBy = _salesOrderOptions.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                // Add mentainences
            };
            orderDetailsList.Add(orderDetailEntity);
        }

        _salesOrder.OrderDetails = orderDetailsList; // Corrected assignment
        return this;
    }

    public IOrder Add()
    {
        if(_salesOrder == null)
        {
            throw new InvalidOperationException("Sales order is not initialized.");
        }
        return _salesOrder;
    }


    private SalesOrderBuilder OrderInvoiceType(InvoiceType orderType)
    {
        switch(orderType)
        {
            case InvoiceType.Cash:
                _salesOrder = new SaleOrder() // Corrected instantiation
                {
                    Customer = _salesOrderOptions.Customer,
                    OrderType = OrderType.Sell, // Corrected enum value
                    InvoiceType = InvoiceType.Cash,
                    OrderDate = _salesOrderOptions.OrderDate,
                    TotalPrice = _salesOrderOptions.TotalPrice,
                    TotalDiscount = _salesOrderOptions.TotalDiscount,
                    TotalPayed = _salesOrderOptions.TotalPayed,
                    TotalRemaining = _salesOrderOptions.TotalRemaining,
                    EmployeeId = _salesOrderOptions.EmployeeId,
                    CreatedBy = _salesOrderOptions.CreatedBy,
                    SalesTeams = _salesOrderOptions.SalesTeam?.Length > 0 ?
                        ((ICollection<SalesTeam>)_salesOrderOptions.SalesTeam?.Select(x => new SalesTeam { EmployeeId = x })!)
                        : [],
                    OrderDetails = []
                };
                break;
            case InvoiceType.Installment:
                _salesOrder = new InstallmentedSaleOrder
                {
                    InvoiceType = InvoiceType.Installment,
                    OrderType = OrderType.Sell, // Corrected enum value
                    OrderDate = _salesOrderOptions.OrderDate,
                    TotalPrice = _salesOrderOptions.TotalPrice,
                    TotalDiscount = _salesOrderOptions.TotalDiscount,
                    TotalPayed = _salesOrderOptions.TotalPayed,
                    TotalRemaining = _salesOrderOptions.TotalRemaining,
                    Customer = _salesOrderOptions.Customer,
                    EmployeeId = _salesOrderOptions.EmployeeId,
                    SalesTeams = _salesOrderOptions.SalesTeam?.Length > 0 ?
                        ((ICollection<SalesTeam>)_salesOrderOptions.SalesTeam?.Select(x => new SalesTeam { EmployeeId = x })!)
                        : [],
                    InstallmentValue = _salesOrderOptions.InstallmentValue,
                    InstallmentPeriodInMonths = _salesOrderOptions.InstallmentPeriodInMonths,
                    EndOfInstallmentDate = _salesOrderOptions.EndOfInstallmentDate,
                    CreatedBy = _salesOrderOptions.CreatedBy,
                    OrderDetails = [],
                };
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(orderType), orderType, null);
        }
        return this;
    }

    private async Task AddCustomerInstallment(bool isInstallment)
    {
        if(isInstallment)
        {
            CustomerInstallment? installment = _unitOfWork.Repository<CustomerInstallment>().Entities
                .FirstOrDefault(x => x.CustomerId == _salesOrderOptions.Customer.Id);
            if(installment is null)
            {
                installment = new CustomerInstallment
                {
                    Customer = _salesOrderOptions.Customer,
                    Balance = _salesOrderOptions.TotalRemaining,
                    InstalmentValue = _salesOrderOptions.InstallmentValue,
                    LastPayment = _salesOrderOptions.OrderDate,
                    CreatedBy = _salesOrderOptions.CreatedBy,
                    CreatedDate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<CustomerInstallment>().AddAsync(installment);
            } else
            {
                installment.Balance += _salesOrder.TotalRemaining;
                installment.InstalmentValue += _salesOrderOptions.InstallmentValue;
                installment.UpdatedBy = _salesOrderOptions.CreatedBy;
                installment.UpdatedDate = DateTime.Now;
                await _unitOfWork.Repository<CustomerInstallment>().UpdateAsync(installment);
            }
        }
    }
}
