using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Zamzam.Application.DTOs.V1;
public class UserRegistrationDto
{
    [Required]
    [EmailAddress]
    public string UserName { get; set; } = string.Empty;
    [Required]
    [PasswordPropertyText]
    public string Password { get; set; } = string.Empty;
}
