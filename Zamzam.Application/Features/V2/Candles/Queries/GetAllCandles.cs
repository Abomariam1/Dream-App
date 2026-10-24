using MediatR;
using Zamzam.Application.DTOs.V2.Candles;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Candles.Queries;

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

