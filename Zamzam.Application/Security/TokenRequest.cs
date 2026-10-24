using System.ComponentModel.DataAnnotations;

namespace Zamzam.Application.Security;
public class TokenRequest
{
    [Required]
    public string Token { get; set; } = string.Empty;
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
