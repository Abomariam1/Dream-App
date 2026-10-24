using System.ComponentModel.DataAnnotations;
using Zamzam.Application.DTOs.V1;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Customers;

public class CustomerDto: DtoBase
{
    public Guid EntityId { get; set; }
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string CustomerName { get; set; } = "عميل افتراضي";

    [MaxLength(12)]
    public string? Phone1 { get; set; } = string.Empty;

    [MaxLength(12)]
    public string? Phone2 { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Address1 { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Address2 { get; set; } = string.Empty;

    public long NationalCardId { get; set; } = 0;

    [MaxLength(250)]
    public string? Notes { get; set; } = string.Empty;
    public bool? IsProplem { get; set; } = false;
    public bool? IsBlackList { get; set; } = false;
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
    public VillageDto? VillageDto { get; set; }

    public static explicit operator CustomerDto(Customer? v) => v == null ? new CustomerDto() :
        new CustomerDto
        {
            EntityId = v.EntityId,
            CustomerId = v.Id,
            CustomerName = v.Name,
            Phone1 = v.Phone1,
            Phone2 = v.Phone2,
            Address1 = v.Address1,
            Address2 = v.Address2,
            NationalCardId = v.NationalCardId,
            Notes = v.Notes,
            VillageId = v.VillageId,
            VillageGuid = v.VillageGuid,
            IsProplem = v.IsProplem,
            IsBlackList = v.IsBlackList,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
            VillageDto = (VillageDto)v.Village
        };
}
