using Dream.Application.DTOs.V1.Candles;
using Dream.Application.Features.V1.Candles.Commands.Create;
using Dream.Application.Features.V1.Candles.Commands.Update;
using Dream.Application.Features.V1.Candles.Queries;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class CandleController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<Result<CandleDto>> CreateCandle(CandleCreateCommand command)
    {
        var userId = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        command.CreatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim is missing"));
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task<Result<CandleDto>> UpdateCandle(CandleUpdateCommand command)
    {
        if(command.CandleId == Guid.Empty)
            return await Result<CandleDto>.FailureAsync("يجب ادخال رقم الشمعة");
        var userId = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

        command.UpdatedBy = Guid.Parse(userId ?? throw new InvalidOperationException("User ID claim is missing"));
        return await mediator.Send(command);
    }

    [HttpGet("getAll")]
    public async Task<Result<List<CandleDto>>> GetAllCandles() =>
         await mediator.Send(new GetAllCandles());

}
