namespace Zamzam.Application.Security;
public class JwtConfig
{
    public string Secret { get; set; } = string.Empty;
    public Uri? ValidEssure { get; set; }
    public Uri? ValidAudiance { get; set; }

}
