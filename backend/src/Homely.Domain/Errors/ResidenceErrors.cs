using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Domain.Errors;

public static class ResidenceErrors
{
    public static readonly Error NotFound = new(
        "Residence.NotFound", "Residence was not found.", ErrorType.NotFound);
}