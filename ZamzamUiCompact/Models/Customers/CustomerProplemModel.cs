using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers
{
    public class CustomerProplemModel : Model
    {
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? ProplemDescription { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ProplemStatus { get; set; }
        public string? ProplemStatusName { get; set; }
        public string? ProplemType { get; set; }
        public string? ProplemTypeName { get; set; }
    }
}
