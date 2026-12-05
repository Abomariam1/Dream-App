using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Villages.Commands.CreateArea;

public class VillageCreatedEvent(Village village): BaseEvent
{
    public Village Village => village;
}
