using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Items.Commands.Update
{
    public class ItemUpdatedEvent(Item item): BaseEvent
    {
        public Item Item { get; } = item;
    }
}
