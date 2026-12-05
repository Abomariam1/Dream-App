using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Features.V1.CollectorVillages.Queries;
using Dream.Application.Features.V1.Customers.Commands.Create;
using Dream.Application.Features.V1.Customers.Commands.Delete;
using Dream.Application.Features.V1.Customers.Commands.Update;
using Dream.Application.Features.V1.Customers.Queries;
using Dream.Application.Features.V1.Customers.Queries.GetAllCustomer;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class CustomerController(IMediator mediator) : ApiControllerBase
{
    [HttpGet]
    public async Task<Result<List<CustomerDto>>> Get() =>
        await mediator.Send(new GetAllCustmersQuery());

    [HttpGet]
    [Route("getallLite")]
    public async Task<Result<List<CustomerLiteDto>>> GetAllCustomersLite() =>
        await mediator.Send(new GetCustomerLiteList());

    [HttpGet]
    [Route("getCustomersLite")]
    public async Task<Result<List<CustomerLiteDto>>> GetAllLite() =>
    await mediator.Send(new GetAllCustomerQuery());

    [HttpGet]
    [Route("getbyAreaLite/{areaId}")]
    public async Task<Result<List<CustomerLiteDto>>> GetByAreaLite(Guid areaId) =>
    await mediator.Send(new GetCustomerByAreaLite(areaId));

    [HttpGet("{areaId}")]
    public async Task<Result<List<CustomerDto>>> GetByArea(Guid areaId) =>
    await mediator.Send(new GetCustomersByAreaQuery(areaId));

    [HttpGet("GetByContains/{custName}")]
    public async Task<Result<List<CustomerQuery>>> GetByContains(string custName) =>
    await mediator.Send(new GetCustomersContainsNameQuery(custName));

    [HttpGet("CollectorCustomers/{collectorId}")]
    public async Task<Result<IEnumerable<CollectorCustomerDto>>> GetCollectorCustomers(Guid collectorId) =>
        await mediator.Send(new CollectorCustomersQuery(collectorId));

    [HttpPost]
    public async Task<Result<CustomerDto>> Create(CreateCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<CustomerDto>.Failure("خطاء");
        }

        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<CustomerDto>> Update(UpdateCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<CustomerDto>.Failure("خطاء");
        }
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpDelete]
    public async Task<Result<Guid>> Delete(DeleteCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<Guid>.Failure(Guid.Empty, "خطاء");
        }

        return await mediator.Send(command);
    }
}
