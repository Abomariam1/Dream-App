using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Governorates.Commands.Create;
public class GovernorateCreatedEvent(Governorate governorate): BaseEvent
{
    public Governorate Governorate => governorate;
}

