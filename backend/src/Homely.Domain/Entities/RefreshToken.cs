using Homely.Domain.Common;
namespace Homely.Domain.Entities;

public sealed class RefreshToken : Entity<Guid>
{
    private RefreshToken()
    {
    }

    public Guid SessionId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    internal static RefreshToken Create(Guid sessionId, string tokenHash, DateTime createdAt,
        DateTime expiresAt)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            TokenHash = tokenHash,
            CreatedAt = createdAt,
            ExpiresAt = expiresAt,
            IsRevoked = false
        };
    }

    internal void Revoke(DateTime now)
    {
        IsRevoked = true;
        RevokedAt = now;
    }
}