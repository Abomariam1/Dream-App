using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Purchases.Commands.Create;
using Dream.Application.Features.V1.Purchases.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

public class PurchaseController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Result<PurchaseDto>>> AddPurchase(PurchaseCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<PurchaseDto>.FailureAsync("يجب ادخال كافة البيانات المطلوبة");
        }
        //{http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier: 8f896ac6-ea2b-46e6-b095-e74d47ea54dc}
        //"8f896ac6-ea2b-46e6-b095-e74d47ea54dc"
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }
    [HttpGet("GetSuppInvIdList")]
    public async Task<ActionResult<Result<List<PurchacesSuppInvDto>>>> GetInvoicesList() =>
        await mediator.Send(new GetInvoicesListQuery());

    [HttpGet("{id}")]
    public async Task<ActionResult<Result<PurchaseDto>>> GetById(int id) =>
        await mediator.Send(new GetPurchaseByIdQuery(id));

}
