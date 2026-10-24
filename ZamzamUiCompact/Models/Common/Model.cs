using System.Text.Json.Serialization;
using ZamzamUiCompact.Models.InterFaces;

namespace ZamzamUiCompact.Models
{
    public class Model: IModel
    {
        [JsonIgnore]
        public Guid? Id { get; set; } = Guid.NewGuid();
    }
}
