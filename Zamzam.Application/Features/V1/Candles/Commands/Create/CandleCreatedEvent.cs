using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Candles.Commands.Create;
public class CandleCreatedEvent(Candle candle): BaseEvent
{
    public Candle Candle { get; } = candle;
}

