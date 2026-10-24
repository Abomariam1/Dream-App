using Zamzam.Application.Common.Mappings;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class EmployeeDTO: DtoBase
{
    public int EmployeeId { get; set; }
    public Guid EmployeeIdGuid { get; set; }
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
    public Guid DepartmentGuid { get; set; }
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
    public VillageDto? Village { get; set; } = new();
    public DepartmentDTO? Department { get; set; } = new();

    public static explicit operator EmployeeDTO(Employee v) => (v == null) ? new() :
         new()
         {
             EmployeeId = v.Id,
             EmployeeIdGuid = v.EntityId,
             EmployeeName = v.Name,
             Phone1 = v.Phone1,
             Phone2 = v.Phone2,
             Address1 = v.Address1,
             Address2 = v.Address2,
             BirthDate = v.BirthDate,
             HireDate = v.HireDate,
             NationalId = v.NationalId,
             JobTitel = v.JobTitel,
             Qualification = v.Qualification,
             Salary = v.Salary,
             Photo = Convert.ToBase64String(v.Photo ?? []),
             NotActive = v.NotActive,
             DepartmentId = v.DepartmentId,
             DepartmentGuid = v.DepartmentGuid,
             VillageId = v.VillageId,
             VillageGuid = v.VillageGuid,
             CreatedBy = v.CreatedBy,
             CreatedDate = v.CreatedDate,
             UpdatedBy = v.UpdatedBy,
             UpdatedDate = v.UpdatedDate,
             Department = (DepartmentDTO)v.Department,
             Village = (VillageDto)v.Village
         };
}
