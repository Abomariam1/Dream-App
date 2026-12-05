using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Departments.Commands.Create;

public record DepartmentCreateCommand : IRequest<Result<DepartmentDTO>>
{
    public string DepartmentName { get; set; } = string.Empty;
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; }
}
internal class DepartmentCreatedCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DepartmentCreateCommand, Result<DepartmentDTO>>
{

    public async Task<Result<DepartmentDTO>> Handle(DepartmentCreateCommand request, CancellationToken cancellationToken)
    {
        //unitOfWork.RecreateCleanDatabase();
        if(request == null) throw new ArgumentNullException(nameof(request));
        Department dep = new()
        {
            Id = Guid.CreateVersion7(),
            DepName = request.DepartmentName,
            CreatedBy = request.CreatedBy
        };
        Department? result = await unitOfWork.Repository<Department>().AddAsync(dep);
        if(result != null)
        {
            result.AddDomainEvent(new DepartmentCreatedEvent(result));
            await unitOfWork.Save(cancellationToken);
            return await Result<DepartmentDTO>.SuccessAsync((DepartmentDTO)result, $"تم اضافة القسم {result.DepName} بنجاح");
        }
        return Result<DepartmentDTO>.Failure("فشل في انشاء القسم");
    }
}
