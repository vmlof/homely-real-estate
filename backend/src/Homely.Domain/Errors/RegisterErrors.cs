using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class RegisterErrors
{
    public static readonly Error InvalidInput =
        new("Register.InvalidInput", "Invalid registration data", ErrorType.None);

    public static readonly Error EmailAlreadyInUse =
        new("Register.EmailAlreadyInUse", "This email address is already in use.", ErrorType.None);
}