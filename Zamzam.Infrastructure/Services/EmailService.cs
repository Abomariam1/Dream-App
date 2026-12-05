using System.Net.Mail;
using Dream.Application.DTOs.V1.Email;
using Dream.Application.Interfaces;

namespace Dream.Infrastructure.Services;

public class EmailService : IEmailService
{
    public async Task SendAsync(EmailRequestDto request)
    {
        SmtpClient? emailClient = new("localhost");
        MailMessage? message = new()
        {
            From = new MailAddress(request.From),
            Subject = request.Subject,
            Body = request.Body
        };
        message.To.Add(new MailAddress(request.To));
        await emailClient.SendMailAsync(message);
    }
}
