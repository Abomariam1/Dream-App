using Zamzam.Application.DTOs.V2.Villages;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.Customers;

public class CustomerDto : DtoBase
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public bool? IsProplem { get; set; } = false;
    public bool? IsBlackList { get; set; } = false;
    public Guid VillageId { get; set; }
    public VillageDto? VillageDto { get; set; }

    public static explicit operator CustomerDto(Customer? v) => v == null ? new CustomerDto() :
        new CustomerDto
        {
            CustomerId = v.Id,
            CustomerName = v.Name,
            Phone1 = v.Phone1,
            Phone2 = v.Phone2,
            Address1 = v.Address1,
            Address2 = v.Address2,
            NationalCardId = v.NationalCardId,
            Notes = v.Notes,
            VillageId = v.VillageId,
            IsProplem = v.IsProplem,
            IsBlackList = v.IsBlackList,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
            VillageDto = (VillageDto)v.Village
        };
}
