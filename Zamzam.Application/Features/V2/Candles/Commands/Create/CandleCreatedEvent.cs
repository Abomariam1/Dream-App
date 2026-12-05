using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V2.Candles.Commands.Create;

public class CandleCreatedEvent(Candle candle) : BaseEvent
{
    public Candle Candle { get; } = candle;
}

