using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.Villages.Commands.CreateArea;
using Zamzam.Application.Features.V1.Villages.Commands.DeleteArea;
using Zamzam.Application.Features.V1.Villages.Commands.UpdateArea;
using Zamzam.Application.Features.V1.Villages.Queries.GetAllVillages;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class VillageController(IMediator mediator) : ApiControllerBase
{
    [HttpGet("GetAll")]
    public async Task<ActionResult<Result<List<VillageDto>>>> GetAllVillages() =>
        await mediator.Send(new GetAllVillagesQuery());

    [HttpGet("GetAllLite")]
    public async Task<Result<List<VillageLiteDto>>> GetAllLiteVillages() =>
    await mediator.Send(new GetAllVillageLiteQuery());

    [HttpGet("GettAllVelagesByCity/{id}")]
    public async Task<ActionResult<Result<List<VillageDto>>>> GettAllVelagesByCity(int id) =>
        await mediator.Send(new GetAllVillagesByCityQuery(id));


    [HttpPost]
    public async Task<ActionResult<Result<VillageDto>>> Create(VillageCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<VillageDto>.FailureAsync("Not valid command");
        }
        command.CreatedBy = HttpContext.User.Identity?.Name;
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult<Result<VillageDto>>> Update(VillageUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<VillageDto>.FailureAsync("Not valid command");
        }
        command.UpdatedBy = HttpContext.User.Identity?.Name;
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Result<int>>> Delete(int id)
    {
        if(!ModelState.IsValid)
        {
            return await Result<int>.FailureAsync(0, "Not valid command");
        }
        return await mediator.Send(new VillageDeleteCommand(id));
    }
}
