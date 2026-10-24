using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Maintainences.Commands.Create;

public record MaintenanceCreateCommand : IRequest<Maintenance>
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int ItemId { get; set; }
    public string UserName { get; set; }
}

internal class MaintenanceCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceCreateCommand, Maintenance>
{
    public async Task<Maintenance> Handle(MaintenanceCreateCommand request, CancellationToken cancellationToken)
    {
        var item = unitOfWork.Repository<Item>().GetById(request.ItemId);
        var order = unitOfWork.Repository<OrderDetail>().GetById(request.OrderId);
        var customer = unitOfWork.Repository<Customer>().GetById(request.CustomerId);
        Maintenance maintenance = new()
        {
            EntityId = Guid.CreateVersion7(),
            OrderId = request.OrderId,
            OrderGuid = order.EntityId,
            CustomerId = request.CustomerId,
            CustomerGuid = customer.EntityId,
            ItemId = request.ItemId,
            ItemGuid = customer.EntityId,
            CreatedBy = "System",
        };
        Maintenance? mainten = await unitOfWork.Repository<Maintenance>().AddAsync(maintenance);
        maintenance.AddDomainEvent(new MaintenanceCreatedEvent(mainten));

        return mainten;
    }
}

