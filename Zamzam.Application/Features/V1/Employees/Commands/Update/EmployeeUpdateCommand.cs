using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Commands.Update;

public record EmployeeUpdateCommand : IRequest<Result<EmployeeDTO>>
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public long NationalId { get; set; }
    public string JobTitel { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal Salary { get; set; }
    public string? Qualification { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public bool NotActive { get; set; }
    public int DepartmentId { get; set; }
    public int VillageId { get; set; }
    public DepartmentDTO? Department { get; set; }
    public string? UpdatedBy { get; set; }
}

internal class EmployeeUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EmployeeUpdateCommand, Result<EmployeeDTO>>
{
    public async Task<Result<EmployeeDTO>> Handle(EmployeeUpdateCommand request, CancellationToken cancellationToken)
    {
        Employee employee = await unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
        if(employee == null)
            return await Result<EmployeeDTO>.FailureAsync("The Employee not found");
        employee.Name = request.EmployeeName;
        employee.Phone1 = request.Phone1;
        employee.Phone2 = request.Phone2;
        employee.Address1 = request.Address1;
        employee.Address2 = request.Address2;
        employee.NationalId = request.NationalId;
        employee.JobTitel = request.JobTitel;
        employee.HireDate = request.HireDate;
        employee.BirthDate = request.BirthDate;
        employee.Salary = request.Salary;
        employee.Qualification = request.Qualification ?? "";
        employee.Photo = [];
        employee.NotActive = request.NotActive;
        employee.DepartmentId = request.DepartmentId;
        employee.VillageId = request.VillageId;
        employee.UpdatedBy = request.UpdatedBy;

        Employee? result = await unitOfWork.Repository<Employee>().UpdateAsync(employee);
        result.AddDomainEvent(new EmployeeUpdateEvent(result));
        int count = await unitOfWork.Save(cancellationToken);
        Employee updated = unitOfWork.Repository<Employee>().Entities
            .Include(x => x.Department)
            .First(x => x.IsDeleted == false && x.Id == result.Id);
        EmployeeDTO? empUpdated = (EmployeeDTO)updated;
        return count > 0 ? Result<EmployeeDTO>.Success(empUpdated!, $"تم تعديل الموظف {empUpdated.EmployeeName} بنجاح.") :
            Result<EmployeeDTO>.Failure($"فشل في تعديل الموظف {empUpdated.EmployeeName} ");
    }
}
