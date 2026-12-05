using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.ReturnPurchases.Commands.Create;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class ReturnPurchaseController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Result<ReturnePurchaseResponse>>> AddReturnPurchasesInvoiceAsync(ReturnePurchaseCreateCommand command)
    {
        if(!ModelState.IsValid)
            return Result<ReturnePurchaseResponse>.Failure("خطاء");
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }
}
