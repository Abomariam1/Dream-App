using System.Data;

namespace Dream.Application.DTOs.V1.Sales;
public class TableDto
{
    //[JsonProperty("root")]
    public DataTable Table { get; set; } = new();

}

