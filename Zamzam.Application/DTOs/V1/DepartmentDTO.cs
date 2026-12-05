using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class DepartmentDTO : DtoBase
{
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public static explicit operator DepartmentDTO(Department? v) => v == null ? new()
        : new DepartmentDTO
        {
            DepartmentId = v.Id,
            DepartmentName = v.DepName,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };
}
