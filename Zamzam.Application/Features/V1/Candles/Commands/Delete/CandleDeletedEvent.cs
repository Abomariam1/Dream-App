using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Candles.Commands.Delete;
public class CandleDeletedEvent(Candle candle): BaseEvent
{
    public Candle Candle { get; } = candle;
}

