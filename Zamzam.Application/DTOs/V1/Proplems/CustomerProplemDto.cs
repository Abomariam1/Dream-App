using Zamzam.Application.DTOs.V1;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Application.DTOs.V1.Proplems;
public class CustomerProplemDto: DtoBase
{
    public Guid EntityId { get; set; }
    public int ProplemId { get; set; }
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public bool IsSolved { get; set; }

    public static explicit operator CustomerProplemDto(CustomerProplem v) => v is not null ? new CustomerProplemDto
    {
        EntityId = v.EntityId,
        ProplemId = v.Id,
        CustomerId = v.CustomerId,
        CustomerGuid = v.CustomerGuid,
        Description = v.Description,
        ProplemType = v.ProplemType,
        IsSolved = v.IsSolved,
        CreatedBy = v.CreatedBy,
    } : new();
}

