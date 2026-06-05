using FluentAssertions;
using PollaMundialista.Domain.Entities;
using PollaMundialista.Domain.Enums;
using PollaMundialista.Domain.Exceptions;
using Xunit;

namespace PollaMundialista.Domain.UnitTests.Entities;

public class UserTests
{
    [Fact]
    public void Create_with_valid_data_returns_user_with_role_User_by_default()
    {
        var user = User.Create("alice", "alice@example.com", "hash");

        user.Username.Should().Be("alice");
        user.Email.Should().Be("alice@example.com");
        user.PasswordHash.Should().Be("hash");
        user.Role.Should().Be(UserRole.User);
        user.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("", "a@b.com", "hash")]
    [InlineData("  ", "a@b.com", "hash")]
    [InlineData("alice", "", "hash")]
    [InlineData("alice", "a@b.com", "")]
    public void Create_with_invalid_data_throws_DomainException(string username, string email, string hash)
    {
        var act = () => User.Create(username, email, hash);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_normalizes_email_to_lowercase()
    {
        var user = User.Create("alice", "Alice@Example.COM", "hash");
        user.Email.Should().Be("alice@example.com");
    }
}
