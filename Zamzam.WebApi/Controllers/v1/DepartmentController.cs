using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Departments.Commands.Create;
using Dream.Application.Features.V1.Departments.Commands.Delete;
using Dream.Application.Features.V1.Departments.Commands.Update;
using Dream.Application.Features.V1.Departments.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class DepartmentController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<DepartmentDTO>> Create(DepartmentCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<DepartmentDTO>.FailureAsync("Fail to create Department...");
        }
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        var res = await mediator.Send(command);
        return res;
    }

    [HttpPut]
    public async Task<Result<DepartmentDTO>> Update(DepartmentUpdateCommand command)
    {
        if(ModelState.IsValid)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
            return await mediator.Send(command);
        }
        return await Result<DepartmentDTO>.FailureAsync("Fail to update Department...");
    }
    [HttpDelete("{id}")]
    public async Task<Result<Guid>> Delete(Guid id)
    {
        if(ModelState.IsValid)
        {
            var command = new DepartmentDeleteCommand(id);
            Result<Guid>? result = await mediator.Send(command);
            return result;
        }
        return await Result<Guid>.FailureAsync(Guid.Empty, "Fail to Delete Department...");
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<DepartmentDTO>>>> Get()
    {
        var result = await mediator.Send(new GetAllDepartmentsQuery());
        return result;
    }
}
