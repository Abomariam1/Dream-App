using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Candles;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Candles.Commands.Update;

public class CandleUpdateCommand : IRequest<Result<CandleDto>>
{
    public Guid CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid UpdatedBy { get; set; } = Guid.Empty;
}

internal class CandleUpdateCommandHandler(IZamzamDb context) : IRequestHandler<CandleUpdateCommand, Result<CandleDto>>
{
    public async Task<Result<CandleDto>> Handle(CandleUpdateCommand request, CancellationToken cancellationToken)
    {
        var candle = await context.Candles.FirstOrDefaultAsync(x => x.Id == request.CandleId, cancellationToken);
        if(candle == null)
            return await Result<CandleDto>.FailureAsync("لم يتم ايجاد الشمعة");

        candle.CandleName = request.CandleName;
        candle.CandelType = (CandleType)request.CandelType;
        candle.LifeExpectancy = request.LifeExpectancy;
        candle.PurchasePrice = request.PurchasePrice;
        candle.SellingPrice = request.SellingPrice;
        candle.UpdatedBy = request.UpdatedBy;

        var result = context.Candles.Update(candle).Entity;
        //result.AddDomainEvent(new CandleCreatedEvent(candle));
        int count = await context.SaveChangesAsync(cancellationToken);
        return count > 0 ? await Result<CandleDto>.SuccessAsync((CandleDto)result) : new Result<CandleDto>();
    }
}

