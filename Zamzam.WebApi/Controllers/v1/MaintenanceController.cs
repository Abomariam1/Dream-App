using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.DTOs.V1.MaintenanceDetails;
using Dream.Application.DTOs.V1.Maintenances;
using Dream.Application.Features.V1.Maintainences.Queries.Common;
using Dream.Application.Features.V1.Maintainences.Queries.Print;
using Dream.Application.Features.V1.MaintenanceDetails.Commands.Create;
using Dream.Application.Features.V1.MaintenanceDetails.Queris;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class MaintenanceController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("villages")]
    public async Task<Result<List<VillageLiteDto>>> GetMaintenanceVillages() =>
        await mediator.Send(new GetMaintenanceVillagesQuery());

    [HttpGet("custmers/{villageId}")]
    public async Task<Result<List<CustomerLiteDto>>> GetCustomers(Guid villageId) =>
        await mediator.Send(new GetMaintenanceCustomersQuery(villageId));

    [HttpGet("items/{customerId}")]
    public async Task<Result<List<MaintenanceItemDto>>> GetItems(Guid customerId) =>
        await mediator.Send(new GetMaintenanceItemsQuery(customerId));

    [HttpGet("details/{customerId}")]
    public async Task<Result<List<MaintenanceFullDetailsDto>>> GetDetails(Guid customerId) =>
    await mediator.Send(new GetCustomerMaintenances(customerId));

    [HttpGet("print")]
    public async Task<Result<List<PrintMaintenanceDto>>> GetToPrint(List<Guid> villages) =>
    await mediator.Send(new PrintToMaintenanceQuery(villages));

    [HttpPost]
    public async Task<Result<MaintenanceDetailDto>> AddDetails(MaintenanceDetailsCreateCommand command) =>
        await mediator.Send(command);
}