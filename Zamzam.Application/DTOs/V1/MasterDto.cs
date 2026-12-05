using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class MasterDto : DtoBase
{
    public Guid MasterId { get; set; }
    public string MasterName { get; set; } = string.Empty;

    public static explicit operator MasterDto(MasterTable? v) => v == null ? new()
        : new MasterDto
        {
            MasterId = v.Id,
            MasterName = v.Name,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };
}
