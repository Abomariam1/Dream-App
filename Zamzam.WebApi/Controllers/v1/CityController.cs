using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Cities.Commands.CreateCommand;
using Dream.Application.Features.V1.Cities.Commands.DeleteCommand;
using Dream.Application.Features.V1.Cities.Commands.UpdateCommand;
using Dream.Application.Features.V1.Cities.Queries;
using Dream.Application.Features.V1.Cities.Queries.GettAll;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class CityController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetAll")]
    public async Task<Result<List<CityDto>>> GetAllCities() =>
        await mediator.Send(new CityGetAllQuery());

    [HttpGet("GetAllByGovernoreteId/{id}")]
    public async Task<Result<List<CityDto>>> GetAllByGovernoreteId(Guid id) =>
        await mediator.Send(new GetAllCitiesByGovernorateId(id));

    [HttpGet("GetAlGovernorates")]
    public async Task<Result<List<GovernorateDto>>> GetAllGovernorates() =>
        await mediator.Send(new GetAllGovernoratesQuery());

    [HttpGet("GetCityById{id}")]
    public async Task<Result<CityDto>> GetCity(Guid id)
    {
        return await mediator.Send(new GetCityByIdQuery(id));
    }


    [HttpPost()]
    public async Task<Result<CityDto>> AddCity(CityCreateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال البيانات كاملة...");

        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        Result<CityDto>? result = await mediator.Send(command);
        return result;
    }

    [HttpPut()]
    public async Task<Result<CityDto>> UpdateCity(CityUpdateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال البيانات كاملة...");
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        Result<CityDto>? result = await mediator.Send(command);
        return result;
    }

    [HttpDelete("{id}")]
    public async Task<Result<CityDto>> DeleteCity(Guid id)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال رقم المركز...");
        Result<CityDto>? result = await mediator.Send(new CityDeleteCommand(id));
        return result;
    }


}
