using Dream.Domain.V2.Common;

namespace Dream.Domain.V2.Entites;

public class Machine: BaseAuditableEntity
{
    public string MachineName { get; set; } = "";
    public string ProssesorId { get; set; } = "";
    public string ProssedorUUID { get; set; } = "";
    public string HardDriveID { get; set; } = "";
}
