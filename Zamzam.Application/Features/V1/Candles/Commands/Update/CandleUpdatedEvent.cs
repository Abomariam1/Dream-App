using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Candles.Commands.Update;
public class CandleUpdatedEvent(Candle candle): BaseEvent
{
    public Candle Candle { get; } = candle;
}

