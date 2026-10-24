using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.Candles;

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

