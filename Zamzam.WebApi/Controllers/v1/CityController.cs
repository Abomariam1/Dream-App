using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.Cities.Commands.CreateCommand;
using Zamzam.Application.Features.V1.Cities.Commands.DeleteCommand;
using Zamzam.Application.Features.V1.Cities.Commands.UpdateCommand;
using Zamzam.Application.Features.V1.Cities.Queries;
using Zamzam.Application.Features.V1.Cities.Queries.GettAll;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class CityController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetAll")]
    public async Task<Result<List<CityDto>>> GetAllCities() =>
        await mediator.Send(new CityGetAllQuery());

    [HttpGet("GetAllByGovernoreteId/{id}")]
    public async Task<Result<List<CityDto>>> GetAllByGovernoreteId(int id) =>
        await mediator.Send(new GetAllCitiesByGovernorateId(id));

    [HttpGet("GetAlGovernorates")]
    public async Task<Result<List<GovernorateDto>>> GetAllGovernorates() =>
        await mediator.Send(new GetAllGovernoratesQuery());

    [HttpGet("GetCityById{id}")]
    public async Task<Result<CityDto>> GetCity(int id)
    {
        return await mediator.Send(new GetCityByIdQuery(id));
    }


    [HttpPost()]
    public async Task<Result<CityDto>> AddCity(CityCreateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال البيانات كاملة...");
        command.CreatedBy = HttpContext.User.Identity?.Name ?? "Anonymous";
        Result<CityDto>? result = await mediator.Send(command);
        return result;
    }

    [HttpPut()]
    public async Task<Result<CityDto>> UpdateCity(CityUpdateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال البيانات كاملة...");
        command.UpdatedBy = HttpContext.User.Identity?.Name ?? "Anonymous";
        Result<CityDto>? result = await mediator.Send(command);
        return result;
    }

    [HttpDelete("{id}")]
    public async Task<Result<CityDto>> DeleteCity(int id)
    {
        if(!ModelState.IsValid)
            return await Result<CityDto>.FailureAsync("برجاء ادخال رقم المركز...");
        Result<CityDto>? result = await mediator.Send(new CityDeleteCommand(id));
        return result;
    }


}
