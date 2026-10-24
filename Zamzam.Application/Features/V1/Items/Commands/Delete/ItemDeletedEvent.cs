using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Items.Commands.Delete
{
    public class ItemDeletedEvent : BaseEvent
    {
        public Item Item { get; }
        public ItemDeletedEvent(Item item)
        {
            Item = item;
        }
    }
}
