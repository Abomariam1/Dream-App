using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.FilterCandleF.Command.Create;
public class FilterCandleCreatedEvent(FilterCandle filterCandel): BaseEvent
{
    public FilterCandle FilterCandel { get; } = filterCandel;
}

