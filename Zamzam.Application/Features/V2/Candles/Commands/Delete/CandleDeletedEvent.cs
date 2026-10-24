using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.Candles.Commands.Delete;

public class CandleDeletedEvent(Candle candle) : BaseEvent
{
    public Candle Candle { get; } = candle;
}

