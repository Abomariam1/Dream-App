using Zamzam.Application.DTOs.V1.Email;

namespace Zamzam.Application.Interfaces;

public interface IEmailService
{
    Task SendAsync(EmailRequestDto request);
}
