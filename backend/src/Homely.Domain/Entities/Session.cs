using Homely.Domain.Common;
namespace Homely.Domain.Entities;

public enum RotationResult
{
    Success,
    InvalidOrExpired,
    TokenReused
}

public sealed class Session : Entity<Guid>
{
    private Session()
    {
    }

    private readonly List<RefreshToken> _tokens = [];
    public int UserId { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public uint Version { get; private set; }

    public IReadOnlyCollection<RefreshToken> Tokens => _tokens.AsReadOnly();

    public static Session Start(int userId, string initialTokenHash, DateTime now,
        DateTime expiresAt)
    {
        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            IsRevoked = false,
            CreatedAt = now
        };

        session._tokens.Add(RefreshToken.Create(session.Id, initialTokenHash, now, expiresAt));
        return session;
    }

    public RotationResult TryRotate(string currentTokenHash, string replacementTokenHash, DateTime now,
        DateTime replacementExpiresAt)
    {
        if (IsRevoked)
            return RotationResult.InvalidOrExpired;

        var currentToken = _tokens.FirstOrDefault(t => t.TokenHash == currentTokenHash);

        if (currentToken is null || currentToken.ExpiresAt <= now)
            return RotationResult.InvalidOrExpired;

        if (currentToken.IsRevoked)
        {
            Revoke(now);
            return RotationResult.TokenReused;
        }

        currentToken.Revoke(now);
        UpdatedAt = UpdatedAt == now ? now.AddTicks(1) : now;
        _tokens.Add(RefreshToken.Create(Id, replacementTokenHash, now, replacementExpiresAt));

        return RotationResult.Success;
    }

    public void Revoke(DateTime now)
    {
        if (IsRevoked)
            return;

        IsRevoked = true;
        RevokedAt = now;
        UpdatedAt = now;

        foreach (var token in _tokens.Where(t => !t.IsRevoked))
        {
            token.Revoke(now);
        }
    }
}