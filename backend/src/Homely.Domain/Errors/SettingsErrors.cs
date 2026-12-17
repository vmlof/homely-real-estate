using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class SettingsErrors
{
    public static Error InvalidInput(string message) =>
        new("Settings.InvalidInput", message, ErrorType.Validation);

    public static readonly Error SamePassword =
        new("Settings.SamePassword",
            "New password must be different.", ErrorType.Validation);
    
    public static readonly Error InvalidCurrentPassword =
        new("Settings.InvalidCurrentPassword",
            "Invalid current password.", ErrorType.Validation);
}