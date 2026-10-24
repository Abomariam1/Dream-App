using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.Departments.Commands.Create;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Departments.Commands.Update;

public record DepartmentUpdateCommand : IRequest<Result<DepartmentDTO>>
{
    public int DepartmentId { get; set; }
    public required string DepartmentName { get; set; }
    public string? UpdatedBy { get; set; }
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
