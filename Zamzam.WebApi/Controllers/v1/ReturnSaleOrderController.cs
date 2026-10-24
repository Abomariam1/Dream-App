using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Pivots;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Features.V1.ReturnSales.Commands.Create;
using Zamzam.Application.Features.V1.ReturnSales.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class ReturnSaleOrderController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<ReturnSaleRespons>> AddReturnSaleOrder(ReturnSaleCreateCommand command)
    {
        if(!ModelState.IsValid) return await Result<ReturnSaleRespons>.FailureAsync("Error");
        command.CreatedBy = HttpContext.User.Identity?.Name ?? "Anonyous";
        return await mediator.Send(command);
    }

    [HttpGet("getorders")]
    public async Task<Result<List<ReturnSalesQueryDto>>> ReturnedSaleQuery(ReturnSalesQuery query)
    {
        if(!ModelState.IsValid) return await Result<List<ReturnSalesQueryDto>>.FailureAsync("Error");
        return await mediator.Send(query);
    }

    [HttpGet("GetItems")]
    public async Task<Result<List<SalesRepresintativesItemsDto>>> GetItems(ReturnSalesRepresintativeItemsQuery query) =>
        await mediator.Send(query);

    [HttpGet("getPivot/{date}")]
    public async Task<Result<List<SalesRepreItemsObject>>> GetRepresintativesItemsPivot(DateTime date)
    {
        Result<List<SalesRepreItemsObject>>? result = await mediator.Send(new ReturnSalesRepresintativeItemsPivot(date));
        return result;
    }

}
