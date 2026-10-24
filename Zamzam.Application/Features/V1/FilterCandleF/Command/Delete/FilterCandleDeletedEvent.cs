using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.FilterCandleF.Command.Delete;
public class FilterCandleDeletedEvent(FilterCandle filterCandle): BaseEvent
{
    public FilterCandle FilterCandle { get; } = filterCandle;
}

