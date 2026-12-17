using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class UserErrors
{
    public static readonly Error UserNotFound = new(
        "User.NotFound", "User not found.", ErrorType.None);

    public static readonly Error ProfileNotFound = new(
        "User.ProfileNotFound", "User profile not found.", ErrorType.NotFound);

    public static readonly Error InvalidRole = new(
        "User.InvalidRole", "Invalid user role.", ErrorType.None);

    public static readonly Error Unauthorized = new(
        "User.Unauthorized", "Authentication required.", ErrorType.Unauthorized);

    public static readonly Error EmptyEmail = new(
        "User.EmptyEmail", "Email cannot be null.", ErrorType.None);

    public static readonly Error EmptyPassword = new(
        "User.EmptyPassword", "password cannot be null", ErrorType.None);
}