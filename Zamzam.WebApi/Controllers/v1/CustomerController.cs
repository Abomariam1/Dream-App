using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Features.V1.CollectorVillages.Queries;
using Zamzam.Application.Features.V1.Customers.Commands.Create;
using Zamzam.Application.Features.V1.Customers.Commands.Delete;
using Zamzam.Application.Features.V1.Customers.Commands.Update;
using Zamzam.Application.Features.V1.Customers.Queries;
using Zamzam.Application.Features.V1.Customers.Queries.GetAllCustomer;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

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
    public async Task<Result<List<CustomerLiteDto>>> GetByAreaLite(int areaId) =>
    await mediator.Send(new GetCustomerByAreaLite(areaId));

    [HttpGet("{areaId}")]
    public async Task<Result<List<CustomerDto>>> GetByArea(int areaId) =>
    await mediator.Send(new GetCustomersByAreaQuery(areaId));

    [HttpGet("GetByContains/{custName}")]
    public async Task<Result<List<CustomerQuery>>> GetByContains(string custName) =>
    await mediator.Send(new GetCustomersContainsNameQuery(custName));

    [HttpGet("CollectorCustomers/{collectorId}")]
    public async Task<Result<IEnumerable<CollectorCustomerDto>>> GetCollectorCustomers(int collectorId) =>
        await mediator.Send(new CollectorCustomersQuery(collectorId));

    [HttpPost]
    public async Task<Result<CustomerDto>> Create(CreateCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<CustomerDto>.Failure("خطاء");
        }
        command.CreatedBy = HttpContext.User.Identity!.Name;
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<CustomerDto>> Update(UpdateCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<CustomerDto>.Failure("خطاء");
        }
        command.UpdatedBy = HttpContext.User.Identity!.Name!;
        return await mediator.Send(command);
    }

    [HttpDelete]
    public async Task<Result<int>> Delete(DeleteCustomerCommand command)
    {
        if(!ModelState.IsValid)
        {
            return Result<int>.Failure(0, "خطاء");
        }
        return await mediator.Send(command);
    }
}
