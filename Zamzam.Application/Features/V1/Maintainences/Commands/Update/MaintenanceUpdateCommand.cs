using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Maintainences.Commands.Update;

public record MaintenanceUpdateCommand : IRequest<Maintenance>
{
    public Guid MaintenanceId { get; set; }
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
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
            result.ProductId = request.ProductId;
            result.AddDomainEvent(new MaintenanceUpdatedEvent(result));
            return result;
        }
        return new Maintenance();
    }
}
