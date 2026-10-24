using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Suppliers.Commands.Delete;

public record SupplierDeleteCommand(int Id) : IRequest<Result<int>>;
internal class SupplierDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SupplierDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SupplierDeleteCommand request, CancellationToken cancellationToken)
    {
        Supplier? toDelete = await unitOfWork.Repository<Supplier>().Entities
            .Where(x => x.Id == request.Id).FirstOrDefaultAsync();
        if(toDelete == null)
        {
            return await Result<int>.FailureAsync($"فشل في حذف المورد");
        }
        Supplier? deleted = await unitOfWork.Repository<Supplier>().SoftDeleteAsync(request.Id);
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(deleted.Id, "تم حذف المورد")
            : await Result<int>.FailureAsync("فشل في حذف المورد");
    }
}
