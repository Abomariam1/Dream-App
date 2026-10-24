using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1.Proplems;
using Zamzam.Application.Features.V1.CustomerProplems.Command.Create;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1
{

    [Authorize]
    public class CustomerProplemController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost]
        public async Task<Result<CustomerProplemDto>> AddProplem(CustomerProplemCreateCommand command) =>
            await mediator.Send(command);
    }
}
