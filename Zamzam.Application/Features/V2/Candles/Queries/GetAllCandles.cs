using MediatR;
using Dream.Application.DTOs.V2.Candles;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V2.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V2.Candles.Queries;

public record GetAllCandles : IRequest<Result<List<CandleDto>>>;
internal class GetAllCandlesHandler(IZamzamDb context) : IRequestHandler<GetAllCandles, Result<List<CandleDto>>>
{
    public async Task<Result<List<CandleDto>>> Handle(GetAllCandles request, CancellationToken cancellationToken)
    {
        List<Candle>? result = [.. context.Candles];
        List<CandleDto>? list = result.ConvertAll(x => (CandleDto)x);
        return await Result<List<CandleDto>>.SuccessAsync(list);

    }
}

