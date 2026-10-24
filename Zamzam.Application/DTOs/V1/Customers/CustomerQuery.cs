namespace Zamzam.Application.DTOs.V1.Customers;
public class CustomerQuery
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string Notes { get; set; } = string.Empty;
    public bool? IsProplem { get; set; } = false;
    public bool? IsBlackList { get; set; } = false;
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
}

