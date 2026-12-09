using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Exceptions;

namespace SmartCount.Domain.Entities.Authentication;

public class RefreshToken
{
    public int Id { get; private set; }
    public int UserId { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public DateTime ExpiresAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public int? ReplacedByTokenId { get; private set; }

    private RefreshToken()
    {
    }

    private RefreshToken(int userId,string tokenHash,DateTime expiresAt,DateTime createdAt)
    {
        Guard.AgainstInvalidId(userId, nameof(UserId));

        tokenHash = Guard.ValidateRequiredText(
            tokenHash,
            128,
            nameof(TokenHash));

        Guard.AgainstDefaultDate(createdAt, nameof(CreatedAt));
        Guard.AgainstDefaultDate(expiresAt, nameof(ExpiresAt));

        if (expiresAt <= createdAt)
        {
            throw new ArgumentException(
                "Expiration must be after creation.",
                nameof(expiresAt));
        }

        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public static RefreshToken Create(int userId,string tokenHash,DateTime expiresAt,DateTime createdAt)
    {
        return new RefreshToken(userId,tokenHash,expiresAt,createdAt);
    }

    public bool IsExpired(DateTime utcNow)
    {
        return utcNow >= ExpiresAt;
    }

    public bool IsRevoked()
    {
        return RevokedAt.HasValue;
    }

    public bool IsActive(DateTime utcNow)
    {
        return !IsRevoked() && !IsExpired(utcNow);
    }

    public void Revoke(DateTime revokedAt,int? replacedByTokenId = null)
    {
        if (IsRevoked())
        {
            throw new DomainException(
                "Refresh token is already revoked.");
        }


        Guard.AgainstDefaultDate(revokedAt, nameof(revokedAt));

        if (revokedAt < CreatedAt)
        {
            throw new ArgumentException(
                "Revocation date cannot be earlier than creation date.",
                nameof(revokedAt));
        }


        if (replacedByTokenId.HasValue)
        {
            Guard.AgainstInvalidId(replacedByTokenId.Value,nameof(replacedByTokenId));
        }

        RevokedAt = revokedAt;
        ReplacedByTokenId = replacedByTokenId;
    }
}