using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.Features.V1.Candles.Commands.Create;
using Zamzam.Application.Features.V1.Candles.Commands.Update;
using Zamzam.Application.Features.V1.Candles.Queries;
using Zamzam.Shared;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class CandleController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<CandleDto>> CreateCandle(CandleCreateCommand command)
    {
        command.CreatedBy = User.Identity!.Name ?? "";
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<CandleDto>> UpdateCandle(CandleUpdateCommand command)
    {
        if(command.CandleId <= 0)
            return await Result<CandleDto>.FailureAsync("يجب ادخال رقم الشمعة");
        command.UpdatedBy = User.Identity!.Name ?? "";
        return await mediator.Send(command);
    }

    [HttpGet("getAll")]
    public async Task<Result<List<CandleDto>>> GetAllCandles() =>
         await mediator.Send(new GetAllCandles());

}
