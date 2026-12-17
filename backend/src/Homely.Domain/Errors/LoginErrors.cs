using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class LoginErrors
{
    public static readonly Error InvalidCredentials = new Error(
        "Login.InvalidCredentials", "Invalid email or password", ErrorType.Unauthorized);
}
