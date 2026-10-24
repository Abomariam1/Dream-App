using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.Features.V1.FilterCandleF.Command.Create;
using Zamzam.Application.Features.V1.FilterCandleF.Query;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class FilterCandlesController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<int>> AddFilterCandle(FilterCandleCreateCommand command)
    {
        command.UserName = User.Identity?.Name;
        return await mediator.Send(command);

    }


    [HttpGet("GetByItemId/{itemId}")]
    public async Task<Result<List<CandleDto>>> GetCandles(int itemId) =>
        await mediator.Send(new GetAllItemCandles(itemId));
}
