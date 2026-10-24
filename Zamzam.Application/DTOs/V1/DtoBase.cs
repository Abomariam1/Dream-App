namespace Zamzam.Application.DTOs.V1;

public class DtoBase
{
    public string? CreatedBy { get; set; } = "";
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public string? UpdatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}