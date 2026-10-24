using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.DTOs.V1.MaintenanceDetails;
using Zamzam.Application.DTOs.V1.Maintenances;
using Zamzam.Application.Features.V1.Maintainences.Queries.Common;
using Zamzam.Application.Features.V1.Maintainences.Queries.Print;
using Zamzam.Application.Features.V1.MaintenanceDetails.Commands.Create;
using Zamzam.Application.Features.V1.MaintenanceDetails.Queris;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class MaintenanceController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("villages")]
    public async Task<Result<List<VillageLiteDto>>> GetMaintenanceVillages() =>
        await mediator.Send(new GetMaintenanceVillagesQuery());

    [HttpGet("custmers/{villageId}")]
    public async Task<Result<List<CustomerLiteDto>>> GetCustomers(int villageId) =>
        await mediator.Send(new GetMaintenanceCustomersQuery(villageId));

    [HttpGet("items/{customerId}")]
    public async Task<Result<List<MaintenanceItemDto>>> GetItems(int customerId) =>
        await mediator.Send(new GetMaintenanceItemsQuery(customerId));

    [HttpGet("details/{customerId}")]
    public async Task<Result<List<MaintenanceFullDetailsDto>>> GetDetails(int customerId) =>
    await mediator.Send(new GetCustomerMaintenances(customerId));

    [HttpGet("print")]
    public async Task<Result<List<PrintMaintenanceDto>>> GetToPrint(List<int> villages) =>
    await mediator.Send(new PrintToMaintenanceQuery(villages));

    [HttpPost]
    public async Task<Result<MaintenanceDetailDto>> AddDetails(MaintenanceDetailsCreateCommand command) =>
        await mediator.Send(command);
}