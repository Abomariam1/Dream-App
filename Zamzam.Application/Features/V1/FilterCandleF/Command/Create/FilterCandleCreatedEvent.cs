using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.FilterCandleF.Command.Create;
public class FilterCandleCreatedEvent(FilterCandle filterCandel): BaseEvent
{
    public FilterCandle FilterCandel { get; } = filterCandel;
}

