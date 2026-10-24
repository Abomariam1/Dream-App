using System;
using System.Collections.Generic;
using System.Text;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class SlaveDto : DtoBase
{
    public string SlaveName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid MasterId { get; set; }
    public int FkId { get; set; }

    public static explicit operator SlaveDto(SlaveTable? v) => v == null ? new()
        : new SlaveDto
        {
            SlaveName = v.Name,
            EntityId = v.EntityId,
            FkId = v.FkId,
            MasterId = v.MasterId,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };

}
