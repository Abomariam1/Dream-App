using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Employees.Commands.Create;

public record EmployeeCreateCommand : IRequest<Result<EmployeeDTO>>
{
    public string EmployeeName { get; set; } = string.Empty;
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long? NationalId { get; set; } = 0;
    public string JobTitel { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal Salary { get; set; }
    public string? Qualification { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public bool IsActive { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid VillageId { get; set; }
    public Guid? CreatedBy { get; set; }
}
internal class EmployeeCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EmployeeCreateCommand, Result<EmployeeDTO>>
{
    public async Task<Result<EmployeeDTO>> Handle(EmployeeCreateCommand request, CancellationToken cancellationToken)
    {
        var department = await unitOfWork.Repository<Department>().GetByIdAsync(request.DepartmentId);
        var village = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        Employee Emp = new()
        {
            Id = Guid.CreateVersion7(),
            Name = request.EmployeeName,
            Phone1 = request.Phone1 ?? "",
            Phone2 = request.Phone2 ?? "",
            Address1 = request.Address1 ?? "",
            Address2 = request.Address2 ?? "",
            NationalId = request.NationalId ?? 0,
            JobTitel = request.JobTitel,
            HireDate = request.HireDate,
            BirthDate = request.BirthDate,
            Salary = request.Salary,
            Qualification = request.Qualification!,
            Photo = [],
            IsActive = request.IsActive,
            DepartmentId = request.DepartmentId,
            VillageId = request.VillageId,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now
        };
        var newEmployee = await unitOfWork.Repository<Employee>().AddAsync(Emp);
        newEmployee.AddDomainEvent(new EmployeeCreateEvent(newEmployee));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? Result<EmployeeDTO>.Success((EmployeeDTO)newEmployee, $"تم انشاء الموظف  {newEmployee.Name} بنجاح.") :
            Result<EmployeeDTO>.Failure($"فشل في انشاء الموظف {request.EmployeeName}.");
    }
}

