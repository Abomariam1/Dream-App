using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Create;
using Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Update;
using Dream.Application.Features.V1.Sales.Commands.Create;
using Dream.Application.Features.V1.Sales.Commands.Update;
using Dream.Application.Features.V1.Sales.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class SaleOrderController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<SaleResponse>> AddSaleInvoice(SaleCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<SaleResponse>.FailureAsync("Not valid command");
        }

        command.CreatedBy = GetUserIdFromClaims();
        var result = await mediator.Send(command);
        return result;
    }

    [HttpPost("installment")]
    public async Task<Result<int>> Createinstallment(InstallmentSaleOrderCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<int>.FailureAsync(0, "Not valid command");
        }
        command.CreatedBy = GetUserIdFromClaims();
        foreach(OrderDetailsDto o in command.OrderDetails!)
            o.CreatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }

    [HttpPut("CashUpdate")]
    public async Task<Result<SaleResponse>> CashUpdate(SaleOrderUpdateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<SaleResponse>.FailureAsync("يجب ادخال الحقول كاملة");
        command.UpdatedBy = GetUserIdFromClaims();

        foreach(OrderDetailsDto o in command.OrderDetails!)
            o.UpdatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }

    [HttpPut("installmentUpdate")]
    public async Task<Result<SaleResponse>> Createinstallment(InstallmentSaleOrderUpdateComman command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<SaleResponse>.FailureAsync("Not valid command");
        }
        command.UpdatedBy = GetUserIdFromClaims();
        foreach(OrderDetailsDto o in command.OrderDetails!)
            o.UpdatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }

    [HttpGet("{custid}")]
    public async Task<Result<List<SaleResponse>>> GetOrdersByCustomers(Guid custid) =>
        await mediator.Send(new GetOrdersByCustomerQuery(custid));

    [HttpGet("salesRepresintativeQuery")]
    public async Task<Result<List<SalesRepresintativesOrdersQuery>>> GetOrdersByCustomers(SalesRepresintativeQueries query) =>
        await mediator.Send(query);

    [HttpGet("GetSalesByCustomer/{customerId}")]
    public async Task<Result<List<SaleResponse>>> GetSalesByCustomer(Guid customerId) =>
        await mediator.Send(new GetSalesOrdersByCustomersQuery(customerId));

    [HttpGet("salesRepresentativesItemsQuery")]
    public async Task<Result<List<SalesRepresintativesItemsDto>>> GetSalesRepresintativItems(GetSalesRepresintativesItemsQuery query) =>
        await mediator.Send(query);

    [HttpGet("salesRepresintativeItemsPivot/{date}")]
    public async Task<Result<List<SalesRepreItemsObject>>> GetRepresintativesItemsPivot(DateTime date) => await mediator
        .Send(new GetSalesRepresintativeItemsPivot(date));

    [HttpGet("getOrderdCustomers")]
    public async Task<Result<List<CustomerDto>>> GetOrderdCustomers() =>
        await mediator.Send(new GetOrderdCustomers());

    [HttpGet("getSalesInstallmentsBetweenDates")]
    public async Task<Result<List<SalesInstallmentsBetweenDatesDto>>> GetSalesInstallmentsBetweenDates(GetInstallmentsSalesWithDatesQuery query) =>
        await mediator.Send(query);

    private Guid GetUserIdFromClaims()
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userIdClaim = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return userIdClaim;
    }
}
//1735