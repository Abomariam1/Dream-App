using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.Features.V1.Seeding;

namespace Zamzam.WebApi.Controllers.v1;

public class SeedingController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult> PostDataAsync(SeedingCommand command) =>
        Ok(await mediator.Send(command));
}
