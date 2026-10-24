namespace Zamzam.Application.DTOs.V2;

public class DtoBase
{
    public Guid? CreatedBy { get; set; } = Guid.Empty;
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public Guid? UpdatedBy { get; set; } = Guid.Empty;
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}