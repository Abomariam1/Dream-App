using Dream.Application.DTOs.V1.Candles;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;

namespace Dream.Application.DTOs.V1.FilterCandleF;

public class FilterCandleDto : DtoBase
{
    public Guid FilterId { get; set; }
    public Guid CandleId { get; set; }
    public FilterType FilterType { get; set; }
    public ProductDTO? Filter { get; set; }
    public CandleDto? Candle { get; set; }

    public static explicit operator FilterCandleDto(FilterCandle v) => v != null ? new FilterCandleDto
    {
        CandleId = v.CandleId,
        FilterType = v.FilterType,
        FilterId = v.FilterId,
        Candle = v.Candle != null ? (CandleDto)v.Candle : new CandleDto(),
        Filter = v.Filter != null ? (ProductDTO)v.Filter : new ProductDTO(),
    } :
        new FilterCandleDto();
}

