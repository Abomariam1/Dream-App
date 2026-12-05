using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Villages.Commands.UpdateArea;

public class VillageUpdateEvent(Village village) : BaseEvent
{
    public Village Village => village;
}
