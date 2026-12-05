using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.FilterCandleF.Command.Delete;
public class FilterCandleDeletedEvent(FilterCandle filterCandle): BaseEvent
{
    public FilterCandle FilterCandle { get; } = filterCandle;
}

