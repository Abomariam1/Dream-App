namespace ZamzamUiCompact.Configuration;
public class LoginSettingsOptions
{
    public bool IsPasswordRemmemberd { get; set; } = false;
    public bool IsAutoLogging { get; set; } = false;
    public DateTime LogedInAt { get; set; } = DateTime.Now;
}
