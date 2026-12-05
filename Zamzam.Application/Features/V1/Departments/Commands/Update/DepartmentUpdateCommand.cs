using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.Departments.Commands.Create;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Departments.Commands.Update;

public record DepartmentUpdateCommand : IRequest<Result<DepartmentDTO>>
{
    public Guid DepartmentId { get; set; }
    public required string DepartmentName { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

internal class DepartmentUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DepartmentUpdateCommand, Result<DepartmentDTO>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<DepartmentDTO>> Handle(DepartmentUpdateCommand request, CancellationToken cancellationToken)
    {
        if(request == null) throw new ArgumentNullException(nameof(request));
        Department? dep = await _unitOfWork.Repository<Department>().GetByIdAsync(request.DepartmentId);
        dep.DepName = request.DepartmentName;
        dep.UpdatedBy = request.UpdatedBy;
        dep.UpdatedDate = DateTime.Now;

        await _unitOfWork.Repository<Department>().UpdateAsync(dep);
        dep.AddDomainEvent(new DepartmentCreatedEvent(dep));
        int count = await _unitOfWork.Save(cancellationToken);
        var depDto = (DepartmentDTO)dep;
        return count > 0 ? await Result<DepartmentDTO>.SuccessAsync(depDto, $"تم تعديل القسم") :
            Result<DepartmentDTO>.Failure($"فشل في تعديل القسم {depDto.DepartmentName}");
    }
}
