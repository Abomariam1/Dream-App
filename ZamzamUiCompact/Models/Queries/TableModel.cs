using System.Data;
using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;
public class TableModel: Model
{
    //[JsonProperty("root")]
    public DataTable Table { get; set; } = new();
}

