namespace Zamzam.Application.DTOs.V1;
public class UserDto
{
    public string Token { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime? Expiration { get; set; }
}
