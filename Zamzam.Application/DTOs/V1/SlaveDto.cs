using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class SlaveDto : DtoBase
{
    public string SlaveName { get; set; } = string.Empty;
    public Guid MasterId { get; set; }
    public Guid FkId { get; set; }

    public static explicit operator SlaveDto(SlaveTable? v) => v == null ? new()
        : new SlaveDto
        {
            SlaveName = v.Name,
            FkId = v.FkId,
            MasterId = v.MasterId,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };

}
