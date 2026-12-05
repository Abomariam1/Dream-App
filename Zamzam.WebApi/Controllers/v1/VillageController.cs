using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Villages.Commands.CreateArea;
using Dream.Application.Features.V1.Villages.Commands.DeleteArea;
using Dream.Application.Features.V1.Villages.Commands.UpdateArea;
using Dream.Application.Features.V1.Villages.Queries.GetAllVillages;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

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
    public async Task<ActionResult<Result<List<VillageDto>>>> GettAllVelagesByCity(Guid id) =>
        await mediator.Send(new GetAllVillagesByCityQuery(id));


    [HttpPost]
    public async Task<ActionResult<Result<VillageDto>>> Create(VillageCreateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<VillageDto>.FailureAsync("Not valid command");
        }
        command.CreatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }


    [HttpPut]
    public async Task<ActionResult<Result<VillageDto>>> Update(VillageUpdateCommand command)
    {
        if(!ModelState.IsValid)
        {
            return await Result<VillageDto>.FailureAsync("Not valid command");
        }
        command.UpdatedBy = GetUserIdFromClaims();
        return await mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<Result<Guid>> Delete(Guid id)
    {
        if(!ModelState.IsValid)
        {
            return await Result<Guid>.FailureAsync(Guid.Empty, "Not valid command");
        }
        return await mediator.Send(new VillageDeleteCommand(id));
    }
    private Guid? GetUserIdFromClaims()
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
    }

}
