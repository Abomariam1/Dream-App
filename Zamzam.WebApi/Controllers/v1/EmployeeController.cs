using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Features.V1.Employees.Commands.Create;
using Dream.Application.Features.V1.Employees.Commands.Delete;
using Dream.Application.Features.V1.Employees.Commands.Update;
using Dream.Application.Features.V1.Employees.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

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
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<EmployeeDTO>> Update(EmployeeUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<EmployeeDTO>.FailureAsync(new EmployeeDTO(), "Not valid command");
        }
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<Result<Guid>> Delete(Guid id)
    {
        if(!ModelState.IsValid)
        {
            return await Result<Guid>.FailureAsync(Guid.Empty, "Not valid command");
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
