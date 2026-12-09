using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;
public class UserModel: Model
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Permission { get; set; } = string.Empty;
}

