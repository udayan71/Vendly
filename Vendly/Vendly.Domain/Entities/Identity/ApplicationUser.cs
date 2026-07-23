using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Vendly.Domain.Entities.Cart;
using Vendly.Domain.Entities;
using Vendly.Domain.Enums;
using Vendly.Domain.Common.Interfaces; 

namespace Vendly.Domain.Entities.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>, IAuditable, ISoftDeletable, IConcurrencyTrackable
{
    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string? ProfileImageUrl { get; private set; }

    public DateOnly? DateOfBirth { get; private set; }

    public Gender? Gender { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime? LastLoginAt { get; private set; }

    #region Audit

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    #endregion

    #region Navigation Properties

    public Cart.Cart? Cart { get; private set; }

    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    public ICollection<Review> Reviews { get; private set; } = new List<Review>();

    public ICollection<Address> Addresses { get; private set; } = new List<Address>();

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    public ICollection<ApplicationUserRole> UserRoles { get; private set; } = new List<ApplicationUserRole>();

    public ICollection<ApplicationUserClaim> Claims { get; private set; } = new List<ApplicationUserClaim>();

    public ICollection<ApplicationUserLogin> Logins { get; private set; } = new List<ApplicationUserLogin>();

    public ICollection<ApplicationUserToken> Tokens { get; private set; } = new List<ApplicationUserToken>();

    #endregion

    private ApplicationUser()
    {
    }

    public ApplicationUser(
        string firstName,
        string lastName,
        string userName,
        string email)
    {
        Id = Guid.NewGuid();

        FirstName = firstName;
        LastName = lastName;

        UserName = userName;
        Email = email;
    }

    public void UpdateProfile(
        string firstName,
        string lastName,
        DateOnly? dateOfBirth,
        Gender? gender,
        string? profileImageUrl)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        ProfileImageUrl = profileImageUrl;
    }

    public void MarkLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
