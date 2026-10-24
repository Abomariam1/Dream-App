using MediatR;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.Features.V1.Candles.Commands.Create;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Candles.Commands.Update;

public class CandleUpdateCommand : IRequest<Result<CandleDto>>
{
    public int CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}

internal class CandleUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CandleUpdateCommand, Result<CandleDto>>
{
    public async Task<Result<CandleDto>> Handle(CandleUpdateCommand request, CancellationToken cancellationToken)
    {
        var candle = await unitOfWork.Repository<Candle>().GetByIdAsync(request.CandleId);
        if(candle == null)
            return await Result<CandleDto>.FailureAsync("لم يتم ايجاد الشمعة");

        candle.CandleName = request.CandleName;
        candle.CandelType = (CandleType)request.CandelType;
        candle.LifeExpectancy = request.LifeExpectancy;
        candle.PurchasePrice = request.PurchasePrice;
        candle.SellingPrice = request.SellingPrice;
        candle.UpdatedBy = request.UpdatedBy;

        var result = await unitOfWork.Repository<Candle>().UpdateAsync(candle);
        result.AddDomainEvent(new CandleCreatedEvent(candle));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<CandleDto>.SuccessAsync((CandleDto)result) : new Result<CandleDto>();
    }
}

