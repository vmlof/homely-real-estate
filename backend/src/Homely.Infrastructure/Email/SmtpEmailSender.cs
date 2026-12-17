using Homely.Application.Abstractions.Email;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Homely.Infrastructure.Email;

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var smtp = options.Value;
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(smtp.FromName, smtp.FromAddress));
        email.To.Add(MailboxAddress.Parse(message.To));
        email.Subject = message.Subject;
        var body = new BodyBuilder { TextBody = message.TextBody, HtmlBody = message.HtmlBody };
        foreach (var image in message.InlineImages)
        {
            var resource = body.LinkedResources.Add(image.FileName, image.Content);
            resource.ContentId = image.ContentId;
        }

        email.Body = body.ToMessageBody();

        await using var client = new SmtpClient();
        await client.ConnectAsync(smtp.Host, smtp.Port, smtp.Security, cancellationToken);

        if (!string.IsNullOrWhiteSpace(smtp.Username) &&
            !string.IsNullOrWhiteSpace(smtp.Password))
            await client.AuthenticateAsync(smtp.Username, smtp.Password, cancellationToken);

        await client.SendAsync(new SmtpSendRequest(email), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
