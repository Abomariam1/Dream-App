namespace Zamzam.Seeding.Models;
public class InstallmentMappingJson
{
    public int InstallmentId { get; set; }
    public string? InstallmentName { get; set; } = string.Empty;
    public DateTime InstallmentDate { get; set; }
    public decimal Payed { get; set; }
    public string? Notes { get; set; } = string.Empty;
}

