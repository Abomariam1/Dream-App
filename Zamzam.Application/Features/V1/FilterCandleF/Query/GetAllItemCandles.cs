using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.FilterCandleF.Query;

public record GetAllItemCandles(int ItemId) : IRequest<Result<List<CandleDto>>>;

public class GetAllItemCandlesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllItemCandles, Result<List<CandleDto>>>
{
    public async Task<Result<List<CandleDto>>> Handle(GetAllItemCandles request, CancellationToken cancellationToken)
    {
        List<FilterCandle>? search = [.. unitOfWork.Repository<FilterCandle>().Entities
            .Include(x => x.Candle)
            .Where(x => x.FilterId == request.ItemId)
            ];
        if(search.Count == 0)
            return await Result<List<CandleDto>>.FailureAsync("لم يتم تسجيل شمعات للفلتر");

        List<CandleDto> candles = [];
        foreach(FilterCandle filter in search)
        {
            candles.Add(filter.Candle != null ? (CandleDto)filter.Candle : new CandleDto());
        }

        return await Result<List<CandleDto>>.SuccessAsync(candles);
    }
}

