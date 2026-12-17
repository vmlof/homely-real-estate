using Homely.Domain.Entities;
using Homely.Domain.Enums;

namespace Homely.Application.UnitTests;

internal static class TerminationTestLease
{
    internal static Lease Create(int id, DateOnly start, DateOnly end)
    {
        var lease = Lease.Create(1, 3, start, end, 1500m, 0m).Value;
        var location = Location.Create("1 Garden Ave", "Torrance", "CA", "US", "90501", 33.8, -118.3).Value;
        var property = Property.Create("Garden Apartment", "A rental description", 1200m, 900m, 40m,
            false, true, 2, 1, 650, PropertyType.Apartment, [Amenity.Parking],
            [HighLight.Heating], [], location, 1, DateTimeOffset.UnixEpoch).Value;
        var manager = Manager.Create(22, "Manager", "+12025550103").Value;
        var tenant = Tenant.Create(23, "Tenant", "+12025550104").Value;
        typeof(Lease).GetProperty(nameof(Lease.Id))!.SetValue(lease, id);
        typeof(Lease).GetProperty(nameof(Lease.Property))!.SetValue(lease, property);
        typeof(Lease).GetProperty(nameof(Lease.Tenant))!.SetValue(lease, tenant);
        typeof(Property).GetProperty(nameof(Property.Manager))!.SetValue(property, manager);
        return lease;
    }
}
