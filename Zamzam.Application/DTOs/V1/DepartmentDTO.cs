using Zamzam.Application.Common.Mappings;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class DepartmentDTO : DtoBase
{
    public int DepartmentId { get; set; }
    public Guid EntityId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public static explicit operator DepartmentDTO(Department? v) => v == null ? new()
        : new DepartmentDTO
        {
            DepartmentId = v.Id,
            EntityId = v.EntityId,
            DepartmentName = v.DepName,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };
}
