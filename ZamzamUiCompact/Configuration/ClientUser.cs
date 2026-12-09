using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Configuration;

public class ClientUser : Model
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; } = DateTime.Now;
}
