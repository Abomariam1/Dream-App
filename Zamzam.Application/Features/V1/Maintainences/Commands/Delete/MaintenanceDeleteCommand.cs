using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Maintainences.Commands.Delete;

public record MaintenanceDeleteCommand(int MaintenanceId) : IRequest<int>;

internal class MaintenanceDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceDeleteCommand, int>
{
    public async Task<int> Handle(MaintenanceDeleteCommand request, CancellationToken cancellationToken)
    {
        var result = await unitOfWork.Repository<Maintenance>().SoftDeleteAsync(request.MaintenanceId);
        if(result != null)
        {
            result.AddDomainEvent(new MaintenanceDeletedEvent(result));
            return result.Id;
        }
        return 0;
    }
}
