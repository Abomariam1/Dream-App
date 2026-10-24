namespace ZamzamUiCompact.Configuration;
public class UserSettingsOPtions
{
    public ClientUser ClientUser { get; set; } = new();
    public LoginSettingsOptions UserSettings { get; set; } = new();
}
