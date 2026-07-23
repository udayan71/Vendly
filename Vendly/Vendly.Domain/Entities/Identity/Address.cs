using Vendly.Domain.Common;

namespace Vendly.Domain.Entities.Identity;

public sealed class Address : BaseEntity
{
    public Guid UserId { get; private set; }

    public ApplicationUser User { get; private set; } = default!;

    public string RecipientName { get; private set; } = string.Empty;

    public string AddressLine1 { get; private set; } = string.Empty;

    public string? AddressLine2 { get; private set; }

    public string City { get; private set; } = string.Empty;

    public string StateOrProvince { get; private set; } = string.Empty;

    public string PostalCode { get; private set; } = string.Empty;

    public string Country { get; private set; } = string.Empty;

    public string? PhoneNumber { get; private set; }

    public bool IsDefaultShipping { get; private set; }

    public bool IsDefaultBilling { get; private set; }

    private Address()
    {
    }

    public Address(Guid userId, string recipientName, string addressLine1, string city, string stateOrProvince, string postalCode, string country, string? addressLine2 = null, string? phoneNumber = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RecipientName = recipientName;
        AddressLine1 = addressLine1;
        AddressLine2 = addressLine2;
        City = city;
        StateOrProvince = stateOrProvince;
        PostalCode = postalCode;
        Country = country;
        PhoneNumber = phoneNumber;
    }

    public void SetAsDefaultShipping() => IsDefaultShipping = true;

    public void SetAsDefaultBilling() => IsDefaultBilling = true;

    public void ClearDefaultShipping() => IsDefaultShipping = false;

    public void ClearDefaultBilling() => IsDefaultBilling = false;
}
