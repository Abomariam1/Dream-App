namespace ZamzamUiCompact.Configuration;

public class AuthenticatedUserSetup(IConfiguration configuration): IConfigureOptions<ClientUser>
{
    public void Configure(ClientUser options)
    {
        if(configuration.GetSection(nameof(ClientUser)).Value == null)
        {
            configuration["ClientUser"] = JsonSerializer.Serialize(options);
        }
        configuration.GetSection(nameof(ClientUser)).Bind(options);
    }
}
