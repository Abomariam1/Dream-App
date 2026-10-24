using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Governorates.Commands.Create;
public class GovernorateCreatedEvent(Governorate governorate): BaseEvent
{
    public Governorate Governorate => governorate;
}

