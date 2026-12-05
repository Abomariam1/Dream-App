using Dream.Application.DTOs.V1.Email;

namespace Dream.Application.Interfaces;

public interface IEmailService
{
    Task SendAsync(EmailRequestDto request);
}
