using MediatR;
using Dream.Application.DTOs.V1.Candles;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Candles.Queries;

public record GetAllCandles : IRequest<Result<List<CandleDto>>>;
internal class GetAllCandlesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCandles, Result<List<CandleDto>>>
{
    public async Task<Result<List<CandleDto>>> Handle(GetAllCandles request, CancellationToken cancellationToken)
    {
        List<Candle>? result = await unitOfWork.Repository<Candle>().GetAllAsync();
        List<CandleDto>? list = result.ConvertAll(x => (CandleDto)x);
        return await Result<List<CandleDto>>.SuccessAsync(list);

    }
}

