using AlphaAgent.Domain.Common;

namespace AlphaAgent.Domain.Users;

// A signed-in person, identified by their Google OIDC subject claim. The local
// Id is our own surrogate key; GoogleSubjectId is the stable external identity.
public sealed class User : Entity, IAggregateRoot
{
    private User()
    {
    }

    private User(Guid id, string googleSubjectId, string email, string displayName)
        : base(id)
    {
        GoogleSubjectId = googleSubjectId;
        Email = email;
        DisplayName = displayName;
        CreatedOnUtc = DateTime.UtcNow;
    }

    public string GoogleSubjectId { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public DateTime CreatedOnUtc { get; private init; }

    public static User Register(string googleSubjectId, string email, string displayName)
    {
        Require(googleSubjectId, nameof(googleSubjectId));
        Require(email, nameof(email));
        return new User(Guid.NewGuid(), googleSubjectId, email, displayName?.Trim() ?? string.Empty);
    }

    public void UpdateProfile(string email, string displayName)
    {
        Require(email, nameof(email));
        Email = email;
        DisplayName = displayName?.Trim() ?? string.Empty;
    }

    private static void Require(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", name);
        }
    }
}
