using Dream.Application.DTOs.V1.Candles;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Candles.Commands.Create;

public record CandleCreateCommand : IRequest<Result<CandleDto>>
{
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;
}

internal class CandleCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CandleCreateCommand, Result<CandleDto>>
{
    public async Task<Result<CandleDto>> Handle(CandleCreateCommand request, CancellationToken cancellationToken)
    {
        Candle candle = new()
        {
            Id = Guid.CreateVersion7(),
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
