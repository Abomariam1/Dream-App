using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Items.Commands.Create;

public class ItemCreatedEvet(Item item): BaseEvent
{
    public Item Item { get; } = item;
}
