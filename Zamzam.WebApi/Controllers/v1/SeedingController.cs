using MediatR;
using Microsoft.AspNetCore.Mvc;
using Dream.Application.Features.V1.Seeding;

namespace Dream.WebApi.Controllers.v1;

public class SeedingController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult> PostDataAsync(SeedingCommand command) =>
        Ok(await mediator.Send(command));
}
