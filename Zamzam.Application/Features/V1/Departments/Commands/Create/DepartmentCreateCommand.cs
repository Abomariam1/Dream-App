using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Departments.Commands.Create;

public record DepartmentCreateCommand : IRequest<Result<DepartmentDTO>>
{
    public string DepartmentName { get; set; } = string.Empty;
    public string? CreatedBy { get; set; }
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
            EntityId = Guid.CreateVersion7(),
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
