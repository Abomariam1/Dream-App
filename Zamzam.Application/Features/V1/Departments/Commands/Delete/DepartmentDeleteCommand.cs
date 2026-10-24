using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Departments.Commands.Delete;

public record DepartmentDeleteCommand : IRequest<Result<int>>
{
    public int Id { get; set; }
    public DepartmentDeleteCommand()
    {

    }

    public DepartmentDeleteCommand(int id)
    {
        Id = id;
    }
}
public class DepartmentDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DepartmentDeleteCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<int>> Handle(DepartmentDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request.Id == 0) { return await Result<int>.FailureAsync("Pleaze choose department for deleting"); }

        Department? dep = await _unitOfWork.Repository<Department>().SoftDeleteAsync(request.Id);
        dep.AddDomainEvent(new DepartmentDeletedEvent(dep));
        var count = await _unitOfWork.Save(cancellationToken);
        return count > 0 ? Result<int>.Success(dep.Id, $"تم حذف القسم {dep.DepName} بنجاح")
            : Result<int>.Failure(0, $"فشل في حذف القسم {dep.DepName}.");
    }
}
