using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Governorates.Commands.Delete;
public class GovernorateDeletedEvent(Governorate governorate): BaseEvent
{
    public Governorate Governorate => governorate;
}

