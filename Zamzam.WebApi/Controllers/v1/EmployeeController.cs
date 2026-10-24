using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Features.V1.Employees.Commands.Create;
using Zamzam.Application.Features.V1.Employees.Commands.Delete;
using Zamzam.Application.Features.V1.Employees.Commands.Update;
using Zamzam.Application.Features.V1.Employees.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class EmployeeController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<EmployeeDTO>> Create(EmployeeCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<EmployeeDTO>.FailureAsync("Not valid command");
        }
        command.CreatedBy = HttpContext.User.Identity!.Name;
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<EmployeeDTO>> Update(EmployeeUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<EmployeeDTO>.FailureAsync(new EmployeeDTO(), "Not valid command");
        }
        command.UpdatedBy = HttpContext.User.Identity!.Name;
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<Result<int>> Delete(int id)
    {
        if(!ModelState.IsValid)
        {
            return await Result<int>.FailureAsync(0, "Not valid command");
        }
        var command = new EmployeeDeleteCommand(id);
        return await mediator.Send(command);
    }

    [HttpGet("getall")]
    public async Task<ActionResult<Result<List<EmployeeDTO>>>> GetAllEmployees()
    {
        Result<List<EmployeeDTO>>? emp = await mediator.Send(new GetAllEmployeesQuery());
        return emp;
    }

    [HttpGet("getallLite")]
    public async Task<ActionResult<Result<List<EmployeeLiteDto>>>> GetAllEmployeeslite()
    {
        Result<List<EmployeeLiteDto>>? emp = await mediator.Send(new GetAllEmployeesLite());
        return emp;
    }

    [HttpGet("getallCollectors")]
    public async Task<Result<List<EmployeeLiteDto>>> GetAllCollectors()
    {
        Result<List<EmployeeLiteDto>>? emp = await mediator.Send(new GetAllCollectorsQuery());
        return emp;
    }
}
