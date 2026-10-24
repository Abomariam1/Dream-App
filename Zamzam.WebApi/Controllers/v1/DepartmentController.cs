using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.Departments.Commands.Create;
using Zamzam.Application.Features.V1.Departments.Commands.Delete;
using Zamzam.Application.Features.V1.Departments.Commands.Update;
using Zamzam.Application.Features.V1.Departments.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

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
        command.CreatedBy = HttpContext.User.Identity!.Name;
        var res = await mediator.Send(command);
        return res;
    }

    [HttpPut]
    public async Task<Result<DepartmentDTO>> Update(DepartmentUpdateCommand command)
    {
        if(ModelState.IsValid)
        {
            command.UpdatedBy = HttpContext.User.Identity!.Name;
            return await mediator.Send(command);
        }
        return await Result<DepartmentDTO>.FailureAsync("Fail to update Department...");
    }
    [HttpDelete("{id}")]
    public async Task<Result<int>> Delete(int id)
    {
        if(ModelState.IsValid)
        {
            var command = new DepartmentDeleteCommand { Id = id };
            Result<int>? result = await mediator.Send(command);
            return result;
        }
        return await Result<int>.FailureAsync(0, "Fail to Delete Department...");
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<DepartmentDTO>>>> Get()
    {
        var result = await mediator.Send(new GetAllDepartmentsQuery());
        return result;
    }
}
