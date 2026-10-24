using MediatR;
using Zamzam.Application.DTOs.V2.Candles;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Candles.Commands.Create;

public record CandleCreateCommand : IRequest<Result<CandleDto>>
{
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;
}

internal class CandleCreateCommandHandler(IZamzamDb context) : IRequestHandler<CandleCreateCommand, Result<CandleDto>>
{
    public async Task<Result<CandleDto>> Handle(CandleCreateCommand request, CancellationToken cancellationToken)
    {
        Candle candle = new()
        {
            CandelType = (CandleType)request.CandelType,
            CandleName = request.CandleName,
            LifeExpectancy = request.LifeExpectancy,
            PurchasePrice = request.PurchasePrice,
            SellingPrice = request.SellingPrice,
            CreatedBy = request.CreatedBy,
        };
        var result = await context.Candles.AddAsync(candle, cancellationToken);
        //result.AddDomainEvent(new CandleCreatedEvent(candle));
        int count = await context.SaveChangesAsync(cancellationToken);
        return count > 0 ? await Result<CandleDto>.SuccessAsync((CandleDto)result.Entity) : new Result<CandleDto>();
    }
}
