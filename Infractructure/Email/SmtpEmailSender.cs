using Application.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Infrastructure.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public SmtpEmailSender(IConfiguration config)
    {
        _config = config; // host/port/credentials come from configuration, never hard-coded
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_config["Smtp:From"]));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();

        // Connect to the SMTP server using TLS on the configured port
        await client.ConnectAsync(_config["Smtp:Host"], int.Parse(_config["Smtp:Port"]), SecureSocketOptions.StartTls);

        // Authenticate using credentials stored in user secrets / environment variables
        await client.AuthenticateAsync(_config["Smtp:Username"], _config["Smtp:Password"]);

        // Actually send the message
        await client.SendAsync(message);

        // Always disconnect cleanly
        await client.DisconnectAsync(true);
    }
}