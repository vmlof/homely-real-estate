using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class AlertErrors
{
    public static readonly Error EmptyPreferences =
        new("Alert.EmptyPreferences", "Provide a frequency or active status", ErrorType.Validation);

    public static readonly Error ConcurrentChange =
        new("Alert.ConcurrentChange", "The alert changed. Refresh and try again.", ErrorType.Conflict);

    public static readonly Error InvalidTenantId =
        new("Alert.InvalidTenantId", "Invalid tenant id", ErrorType.Validation);

    public static readonly Error EmptyCity =
        new("Alert.EmptyCity", "City is required", ErrorType.Validation);

    public static readonly Error InvalidMaxMonthlyRent =
        new("Alert.InvalidMaxMonthlyRent",
            "Maximum monthly rent must be greater than zero", ErrorType.Validation);

    public static readonly Error InvalidMinimumBedrooms =
        new("Alert.InvalidMinimumBedrooms",
            "Minimum bedrooms cannot be negative", ErrorType.Validation);

    public static readonly Error InvalidFrequency =
        new("Alert.InvalidFrequency",
            "Invalid alert frequency", ErrorType.Validation);

    public static readonly Error EmptyEmail =
        new("Alert.EmptyEmail",
            "Email is required", ErrorType.Validation);
    
    public static readonly Error InvalidEmail =
        new("Alert.InvalidEmail",
            "Invalid email", ErrorType.Validation);
    
    public static readonly Error NotFound =
        new("Alert.NotFound",
            "Alert not found", ErrorType.NotFound);
}
