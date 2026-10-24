using System;
using System.Collections.Generic;
using System.Text;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class MasterDto : DtoBase
{
    public Guid EntityId { get; set; }
    public int MasterId { get; set; }
    public string MasterName { get; set; } = string.Empty;

    public static explicit operator MasterDto(MasterTable? v) => v == null ? new()
        : new MasterDto
        {
            EntityId = v.EntityId,
            MasterId = v.Id,
            MasterName = v.Name,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };
}
