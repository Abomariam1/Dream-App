namespace Zamzam.Seeding.Models.Orders;

public class CustomerOrderModel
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

}
