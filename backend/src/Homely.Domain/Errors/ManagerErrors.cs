using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class ManagerErrors
{
    public static readonly Error NotFound = new(
        "Manager.NotFound", "Manager not found.", ErrorType.NotFound);

    public static readonly Error InvalidUserId = new(
        "Manager.InvalidUserId", "Invalid user ID.", ErrorType.None);

    public static readonly Error EmptyName = new(
        "Manager.EmptyName", "Name cannot be null.", ErrorType.None);

    public static readonly Error EmptyPhoneNumber = new(
        "Manager.EmptyPhoneNumber", "Phone number cannot be null.", ErrorType.None);
}
