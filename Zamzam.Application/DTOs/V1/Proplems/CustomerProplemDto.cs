using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;

namespace Dream.Application.DTOs.V1.Proplems;

public class CustomerProplemDto : DtoBase
{
    public Guid ProplemId { get; set; }
    public Guid CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public bool IsSolved { get; set; }

    public static explicit operator CustomerProplemDto(CustomerProplem v) => v is not null ? new CustomerProplemDto
    {
        ProplemId = v.Id,
        CustomerId = v.CustomerId,
        Description = v.Description,
        ProplemType = v.ProplemType,
        IsSolved = v.IsSolved,
        CreatedBy = v.CreatedBy,
    } : new();
}

