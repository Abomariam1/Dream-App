using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Application.DTOs.V2.Candles;

public class CandleDto : DtoBase
{
    public Guid CandleId { get; set; }
    public CandleType CandelType { get; set; }
    public string CandleName { get; set; } = string.Empty;
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }

    public static explicit operator CandleDto(Candle v) => v == null ? new CandleDto() : new CandleDto
    {
        CandleId = v.Id,
        CandelType = v.CandelType,
        CandleName = v.CandleName,
        LifeExpectancy = v.LifeExpectancy,
        PurchasePrice = v.PurchasePrice,
        SellingPrice = v.SellingPrice,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    };
}

