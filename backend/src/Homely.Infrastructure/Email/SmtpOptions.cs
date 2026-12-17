using MailKit.Security;

namespace Homely.Infrastructure.Email;

public sealed class SmtpOptions
{
    public const string SectionName = "Email:Smtp";
    public string Host { get; init; } = "";
    public int Port { get; init; }
    public SecureSocketOptions Security { get; init; } = SecureSocketOptions.StartTls;
    public string FromAddress { get; init; } = "";
    public string FromName { get; init; } = "Homely";
    public string? Username { get; init; }
    public string? Password { get; init; }
}