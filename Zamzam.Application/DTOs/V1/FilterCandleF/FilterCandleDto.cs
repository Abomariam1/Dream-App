using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Application.DTOs.V1.FilterCandleF;
public class FilterCandleDto: DtoBase
{
    public int FilterId { get; set; }
    public int CandleId { get; set; }
    public FilterType FilterType { get; set; }
    public ItemDTO? Filter { get; set; }
    public CandleDto? Candle { get; set; }

    public static explicit operator FilterCandleDto(FilterCandle v) => v != null ? new FilterCandleDto
    {
        CandleId = v.CandleId,
        FilterType = v.FilterType,
        FilterId = v.FilterId,
        Candle = v.Candle != null ? (CandleDto)v.Candle : new CandleDto(),
        Filter = v.Filter != null ? (ItemDTO)v.Filter : new ItemDTO(),
    } :
        new FilterCandleDto();
}

