namespace ZamzamUiCompact.Models.Requests;

public class InstallmentQueryRequst
{
    public QueryParameter QueryParameter { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid EmployeeId { get; set; }
}

