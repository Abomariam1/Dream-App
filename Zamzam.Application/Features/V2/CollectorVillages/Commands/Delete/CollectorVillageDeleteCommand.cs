using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Commands.Delete;

public record CollectorVillageDeleteCommand() : IRequest<Result<int>>
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }

}

internal class CollectorVillageDeleteCommandHandler(IZamzamDb context) : IRequestHandler<CollectorVillageDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CollectorVillageDeleteCommand request, CancellationToken cancellationToken)
    {
        var cv = await context.CollectorVillages
            .FirstOrDefaultAsync(x => x.VillageId == request.VillageId, cancellationToken: cancellationToken);
        if(cv == null)
            return await Result<int>.FailureAsync(0, "error");
        var removed = context.CollectorVillages.Remove(cv).Entity;
        removed.AddDomainEvent(new CollectorVillageDeletedEvent(removed));
        int count = await context.SaveChangesAsync(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count)
            : await Result<int>.FailureAsync(0, "لم تحذف المنطقة للمحصل");

    }
}
