using System;
using System.Collections.Generic;
using System.Text;
using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class MasterTable : BaseAuditableEntity
{
    public string Name { get; set; } = "";
    public virtual ICollection<SlaveTable>? Slaves { get; set; }

}
