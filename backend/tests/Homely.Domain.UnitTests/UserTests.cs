using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Errors;
using Xunit;

namespace Homely.Domain.UnitTests;

public sealed class UserTests
{
    [Fact]
    public void ChangingPasswordRequiresTheCurrentPasswordAndADifferentReplacement()
    {
        var hasher = new TestPasswordHasher();
        var user = User.Create("user@example.test", hasher.Hash("old-password"), Role.Tenant).Value;

        Assert.Equal(SettingsErrors.InvalidCurrentPassword,
            user.ChangePassword("wrong-password", "new-password", hasher).Error);
        Assert.Equal(SettingsErrors.SamePassword,
            user.ChangePassword("old-password", "old-password", hasher).Error);
        Assert.Equal(hasher.Hash("old-password"), user.PasswordHash);

        Assert.True(user.ChangePassword("old-password", "new-password", hasher).IsSuccess);
        Assert.Equal(hasher.Hash("new-password"), user.PasswordHash);
    }

    [Fact]
    public void ChangingEmailStoresItsNormalizedValue()
    {
        var user = User.Create("user@example.test", "stored-hash", Role.Tenant).Value;

        Assert.True(user.ChangeEmail("  Another@EXAMPLE.test  ").IsSuccess);
        Assert.Equal("another@example.test", user.Email);
    }

    private sealed class TestPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"test:{password}";

        public bool Verify(string password, string passwordHash) => Hash(password) == passwordHash;
    }
}
