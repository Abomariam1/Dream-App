using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;

namespace Dream.Application.Features.V2.Candles.Commands.Update;

public class CandleUpdatedEvent(Candle candle) : BaseEvent
{
    public Candle Candle { get; } = candle;
}

