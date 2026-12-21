using Application.Interfaces.Services;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Infrastructure.Email;

public class MailKitEmailService(IConfiguration configuration, ILogger<MailKitEmailService> logger) : IEmailService
{
    public async Task SendAsync(string email, string subject, string body, CancellationToken ct)
    {
        var host = configuration["Smtp:Host"];
        if (string.IsNullOrEmpty(host))
        {
            logger.LogInformation("SMTP is not configured, email skipped");
            return;
        }

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(configuration["Smtp:From"]));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient { Timeout = 10000 };
        await client.ConnectAsync(host, configuration.GetValue("Smtp:Port", 587), cancellationToken: ct);
        if (!string.IsNullOrEmpty(configuration["Smtp:User"]))
            await client.AuthenticateAsync(configuration["Smtp:User"], configuration["Smtp:Password"], ct);
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }
}
