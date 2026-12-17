namespace Homely.Application.Abstractions;

public interface ICurrentUser
{
    int UserId { get; }

    string Email { get; }

    bool IsAuthenticated { get; }
}