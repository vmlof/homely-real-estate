using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public class TenantErrors
{
    public static readonly Error InvalidUserId = new(
        "Tenant.InvalidUserId", "Invalid user ID.", ErrorType.None);

    public static readonly Error EmptyName = new(
        "Tenant.EmptyName", "Name cannot be null.", ErrorType.None);

    public static readonly Error EmptyPhoneNumber = new(
        "Tenant.EmptyPhoneNumber", "Phone number cannot be null.", ErrorType.None);
}