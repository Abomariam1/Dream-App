using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Maintainences.Commands.Delete;

public record MaintenanceDeleteCommand(Guid MaintenanceId) : IRequest<Guid>;

internal class MaintenanceDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceDeleteCommand, Guid>
{
    public async Task<Guid> Handle(MaintenanceDeleteCommand request, CancellationToken cancellationToken)
    {
        var result = await unitOfWork.Repository<Maintenance>().SoftDeleteAsync(request.MaintenanceId);
        if(result != null)
        {
            result.AddDomainEvent(new MaintenanceDeletedEvent(result));
            return result.Id;
        }
        return Guid.Empty;
    }
}
