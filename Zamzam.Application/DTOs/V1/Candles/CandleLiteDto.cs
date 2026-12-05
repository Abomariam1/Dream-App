using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Candles;

public class CandleLiteDto
{
    public Guid CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;

    public static explicit operator CandleLiteDto(Candle v) => v is null ? new CandleLiteDto() :
        new CandleLiteDto()
        {
            CandleId = v.Id,
            CandleName = v.CandleName,
        };
}

