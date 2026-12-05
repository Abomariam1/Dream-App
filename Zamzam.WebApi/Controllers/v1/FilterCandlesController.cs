using Dream.Application.DTOs.V1.Candles;
using Dream.Application.Features.V1.FilterCandleF.Command.Create;
using Dream.Application.Features.V1.FilterCandleF.Query;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class FilterCandlesController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<int>> AddFilterCandle(FilterCandleCreateCommand command)
    {
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        command.UserName = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim not found."));
        return await mediator.Send(command);

    }


    [HttpGet("GetByItemId/{itemId}")]
    public async Task<Result<List<CandleDto>>> GetCandles(Guid ProductId) =>
        await mediator.Send(new GetAllItemCandles(ProductId));
}
