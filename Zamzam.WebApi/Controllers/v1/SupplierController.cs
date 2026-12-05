using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Suppliers.Commands.Create;
using Dream.Application.Features.V1.Suppliers.Commands.Delete;
using Dream.Application.Features.V1.Suppliers.Commands.Update;
using Dream.Application.Features.V1.Suppliers.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class SupplierController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Result<SupplierDto>>> AddSupplier(SupplierCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        command.CreatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }


    [HttpPut]
    public async Task<ActionResult<Result<SupplierDto>>> UpdateSupplier(SupplierUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        command.UpdatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Result<Guid>>> DeleteSupplier(Guid id)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new SupplierDeleteCommand(id);
        return await mediator.Send(command);
    }
    [HttpGet]
    public async Task<ActionResult<Result<List<SupplierDto>>>> GetAll() =>
        await mediator.Send(new GetAllSupliiersQuery());

    [HttpGet("{id}")]
    public async Task<ActionResult<Result<SupplierDto>>> GetSupplierById(Guid id)
    {
        if(ModelState.IsValid)
            return BadRequest();
        return await mediator.Send(new GetSupplierByIdQuery(id));
    }
    private Guid GetUserIdFromClaims()
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
    }

}
