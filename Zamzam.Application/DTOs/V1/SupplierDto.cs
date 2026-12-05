using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class SupplierDto : DtoBase
{
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public static explicit operator SupplierDto(Supplier v) => new()
    {
        SupplierId = v.Id,
        SupplierName = v.Name,
        Phone = v.Phone,
        Address = v.Address,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    };
}
