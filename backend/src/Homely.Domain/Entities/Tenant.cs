using Homely.Domain.Common;
using Homely.Domain.Errors;

namespace Homely.Domain.Entities;

public sealed class Tenant : Entity<int>
{
    private Tenant()
    {
    }

    private Tenant(int userId, string name, string phoneNumber)
    {
        UserId = userId;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public string Name { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;
    private readonly List<RentalApplication> _applications = new();
    private readonly List<Lease> _leases = new();
    private readonly List<FavoriteProperty> _favoriteProperties = new();
    public IReadOnlyCollection<RentalApplication> Applications => _applications.AsReadOnly();
    public IReadOnlyCollection<Lease> Leases => _leases.AsReadOnly();
    public IReadOnlyCollection<FavoriteProperty> FavoriteProperties => _favoriteProperties.AsReadOnly();

    public static Result<Tenant> Create(int userId, string name, string phoneNumber)
    {
        if (userId <= 0)
            return Result<Tenant>.Failure(TenantErrors.InvalidUserId);

        if (string.IsNullOrEmpty(name))
            return Result<Tenant>.Failure(TenantErrors.EmptyName);

        if (string.IsNullOrEmpty(phoneNumber))
            return Result<Tenant>.Failure(TenantErrors.EmptyPhoneNumber);

        var tenant = new Tenant(userId, name, phoneNumber);
        return Result<Tenant>.Success(tenant);
    }

    public Result Update(string? name, string? phoneNumber)
    {
        if (string.IsNullOrEmpty(name))
            return Result.Failure(TenantErrors.EmptyName);

        if (string.IsNullOrEmpty(phoneNumber))
            return Result.Failure(TenantErrors.EmptyPhoneNumber);

        Name = name;
        PhoneNumber = phoneNumber;
        return Result.Success();
    }

    public Result AddFavoriteProperty(int propertyId)
    {
        if (propertyId <= 0)
            return Result.Failure(PropertyErrors.InvalidId);

        if (_favoriteProperties.Any(x => x.PropertyId == propertyId))
            RemoveFavoriteProperty(propertyId);

        _favoriteProperties.Add(new FavoriteProperty(propertyId, Id));

        return Result.Success();
    }

    public Result RemoveFavoriteProperty(int propertyId)
    {
        var favorite = _favoriteProperties
            .FirstOrDefault(x => x.PropertyId == propertyId);

        if (favorite is not null)
            _favoriteProperties.Remove(favorite);

        return Result.Success();
    }
}