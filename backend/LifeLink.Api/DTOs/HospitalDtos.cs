using System.ComponentModel.DataAnnotations;
using LifeLink.Api.Entities;

namespace LifeLink.Api.DTOs;

public class HospitalRegistrationDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, Phone]
    public string Phone { get; set; } = "";

    [Required, StringLength(250)]
    public string Address { get; set; } = "";

    [Required, StringLength(100)]
    public string City { get; set; } = "";

    [Required, StringLength(100)]
    public string LicenseNumber { get; set; } = "";
}

public class HospitalUpdateDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = "";

    [Required, Phone]
    public string Phone { get; set; } = "";

    [Required, StringLength(250)]
    public string Address { get; set; } = "";

    [Required, StringLength(100)]
    public string City { get; set; } = "";
}

public class HospitalResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public string Address { get; set; } = "";

    public string City { get; set; } = "";

    public string LicenseNumber { get; set; } = "";

    public HospitalApprovalStatus ApprovalStatus { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}

public class BloodInventoryDto
{
    public HospitalBloodGroup BloodGroup { get; set; }

    [Range(0, 100000)]
    public int UnitsAvailable { get; set; }
}

public class BloodRequestCreateDto
{
    public HospitalBloodGroup BloodGroup { get; set; }

    [Range(1, 10000)]
    public int UnitsRequired { get; set; }

    [Required]
    public string PatientName { get; set; } = "";

    [Required, Phone]
    public string ContactNumber { get; set; } = "";

    [Required]
    public string HospitalAddress { get; set; } = "";

    public string Notes { get; set; } = "";
}

public class BloodRequestStatusDto
{
    public HospitalRequestStatus Status { get; set; }
}