using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Commands.Create;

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
    public bool NotActive { get; set; }
    public int DepartmentId { get; set; }
    public int VillageId { get; set; }
    public string? CreatedBy { get; set; }
}
internal class EmployeeCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EmployeeCreateCommand, Result<EmployeeDTO>>
{
    public async Task<Result<EmployeeDTO>> Handle(EmployeeCreateCommand request, CancellationToken cancellationToken)
    {
        var department = await unitOfWork.Repository<Department>().GetByIdAsync(request.DepartmentId);
        var village = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        Employee Emp = new()
        {
            EntityId = Guid.CreateVersion7(),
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
            NotActive = request.NotActive,
            DepartmentId = request.DepartmentId,
            DepartmentGuid = department!.EntityId,
            VillageId = request.VillageId,
            VillageGuid = village!.EntityId,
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

