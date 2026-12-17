namespace Homely.Application.Abstractions.Email;

public sealed record EmailMessage(string To, string Subject, string TextBody, string? HtmlBody = null)
{
    public IReadOnlyList<EmailInlineImage> InlineImages { get; init; } = [];
}

public sealed record EmailInlineImage(string ContentId, string FileName, byte[] Content);