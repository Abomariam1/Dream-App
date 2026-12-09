using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class SalesTeamModel : Model
{
    public Guid OrderId { get; set; }
    public Guid EmployeeId { get; set; }
    public string? SaleName { get; set; }

}

