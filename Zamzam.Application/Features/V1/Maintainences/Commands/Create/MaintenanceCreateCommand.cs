using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Maintainences.Commands.Create;

public record MaintenanceCreateCommand : IRequest<Maintenance>
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ItemId { get; set; }
    public Guid UserId { get; set; }
}

internal class MaintenanceCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceCreateCommand, Maintenance>
{
    public async Task<Maintenance> Handle(MaintenanceCreateCommand request, CancellationToken cancellationToken)
    {
        var item = unitOfWork.Repository<Product>().GetById(request.ItemId);
        var order = unitOfWork.Repository<OrderDetail>().GetById(request.OrderId);
        var customer = unitOfWork.Repository<Customer>().GetById(request.CustomerId);
        Maintenance maintenance = new()
        {
            OrderId = request.OrderId,
            CustomerId = request.CustomerId,
            ProductId = request.ItemId,
            CreatedBy = request.UserId,
        };
        Maintenance? mainten = await unitOfWork.Repository<Maintenance>().AddAsync(maintenance);
        maintenance.AddDomainEvent(new MaintenanceCreatedEvent(mainten));

        return mainten;
    }
}

