using MediatR;

namespace Zamzam.Domain.V1.Common;

public class BaseEvent : INotification
{
    public DateTime DateOccurred { get; protected set; } = DateTime.UtcNow;
}
