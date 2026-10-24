using MediatR;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Candles.Commands.Create;

public record CandleCreateCommand : IRequest<Result<CandleDto>>
{
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

internal class CandleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CandleCreateCommand, Result<CandleDto>>
{
    public async Task<Result<CandleDto>> Handle(CandleCreateCommand request, CancellationToken cancellationToken)
    {
        Candle candle = new()
        {
            EntityId = Guid.CreateVersion7(),
            CandelType = (CandleType)request.CandelType,
            CandleName = request.CandleName,
            LifeExpectancy = request.LifeExpectancy,
            PurchasePrice = request.PurchasePrice,
            SellingPrice = request.SellingPrice,
            CreatedBy = request.CreatedBy,
        };
        var result = await unitOfWork.Repository<Candle>().AddAsync(candle);
        result.AddDomainEvent(new CandleCreatedEvent(candle));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<CandleDto>.SuccessAsync((CandleDto)result) : new Result<CandleDto>();
    }
}
