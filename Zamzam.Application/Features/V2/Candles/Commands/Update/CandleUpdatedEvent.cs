using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.Candles.Commands.Update;

public class CandleUpdatedEvent(Candle candle) : BaseEvent
{
    public Candle Candle { get; } = candle;
}

