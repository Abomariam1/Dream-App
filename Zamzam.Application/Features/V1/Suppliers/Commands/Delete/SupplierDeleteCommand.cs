using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Suppliers.Commands.Delete;

public record SupplierDeleteCommand(Guid Id) : IRequest<Result<Guid>>;
internal class SupplierDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SupplierDeleteCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(SupplierDeleteCommand request, CancellationToken cancellationToken)
    {
        Supplier? toDelete = await unitOfWork.Repository<Supplier>().Entities
            .Where(x => x.Id == request.Id).FirstOrDefaultAsync();
        if(toDelete == null)
        {
            return await Result<Guid>.FailureAsync($"فشل في حذف المورد");
        }
        Supplier? deleted = await unitOfWork.Repository<Supplier>().SoftDeleteAsync(request.Id);
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<Guid>.SuccessAsync(deleted.Id, "تم حذف المورد")
            : await Result<Guid>.FailureAsync("فشل في حذف المورد");
    }
}
