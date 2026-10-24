using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Maintainences.Commands.Update;

public record MaintenanceUpdateCommand : IRequest<Maintenance>
{
    public int MaintenanceId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int ItemId { get; set; }
}

internal class MaintenanceUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceUpdateCommand, Maintenance>
{
    public async Task<Maintenance> Handle(MaintenanceUpdateCommand request, CancellationToken cancellationToken)
    {
        var result = await unitOfWork.Repository<Maintenance>().GetByIdAsync(request.MaintenanceId);
        if(result != null)
        {
            result.OrderId = request.OrderId;
            result.CustomerId = request.CustomerId;
            result.ItemId = request.ItemId;
            result.AddDomainEvent(new MaintenanceUpdatedEvent(result));
            return result;
        }
        return new Maintenance();
    }
}
