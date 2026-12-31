
using System.ComponentModel.DataAnnotations;
using LifeLink.Api.Entities;

namespace LifeLink.Api.DTOs;

public class DonorRegistrationRequest
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), StringLength(100)]
    public string Password { get; set; } = "";

    [Required]
    public BloodGroup BloodGroup { get; set; }

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = "";

    [Required, StringLength(100)]
    public string City { get; set; } = "";

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }
}

public class DonorProfileUpdateRequest
{
    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = "";

    [Required, StringLength(100)]
    public string City { get; set; } = "";

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }
}

public class AvailabilityRequest
{
    public bool IsAvailable { get; set; }
}

public class DonorResponseDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    public BloodGroup BloodGroup { get; set; }

    public string Phone { get; set; } = "";

    public string City { get; set; } = "";

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public bool IsAvailable { get; set; }

    public VerificationStatus VerificationStatus { get; set; }

    public DateTime? LastDonationAtUtc { get; set; }
}

public class DonationHistoryDto
{
    public Guid Id { get; set; }

    public DateTime DonationDateUtc { get; set; }

    public int UnitsDonated { get; set; }

    public string Notes { get; set; } = "";
}
