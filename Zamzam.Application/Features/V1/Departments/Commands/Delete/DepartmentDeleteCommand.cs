using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Departments.Commands.Delete;

public record DepartmentDeleteCommand(Guid Id) : IRequest<Result<Guid>>;
public class DepartmentDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DepartmentDeleteCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(DepartmentDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request.Id == Guid.Empty) { return await Result<Guid>.FailureAsync("Pleaze choose department for deleting"); }

        Department? dep = await _unitOfWork.Repository<Department>().SoftDeleteAsync(request.Id);
        dep.AddDomainEvent(new DepartmentDeletedEvent(dep));
        var count = await _unitOfWork.Save(cancellationToken);
        return count > 0 ? Result<Guid>.Success(dep.Id, $"تم حذف القسم {dep.DepName} بنجاح")
            : Result<Guid>.Failure(Guid.Empty, $"فشل في حذف القسم {dep.DepName}.");
    }
}
