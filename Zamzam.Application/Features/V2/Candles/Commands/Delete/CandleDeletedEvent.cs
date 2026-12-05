using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;

namespace Dream.Application.Features.V2.Candles.Commands.Delete;

public class CandleDeletedEvent(Candle candle) : BaseEvent
{
    public Candle Candle { get; } = candle;
}

