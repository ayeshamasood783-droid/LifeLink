using System.ComponentModel.DataAnnotations;

namespace LifeLink.Api.Entities;

public enum HospitalApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum HospitalBloodGroup
{
    APositive = 1,
    ANegative = 2,
    BPositive = 3,
    BNegative = 4,
    ABPositive = 5,
    ABNegative = 6,
    OPositive = 7,
    ONegative = 8
}

public enum HospitalRequestStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Fulfilled = 4,
    Cancelled = 5
}

public class Hospital
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = "";

    [Required, MaxLength(20)]
    public string Phone { get; set; } = "";

    [Required, MaxLength(250)]
    public string Address { get; set; } = "";

    [Required, MaxLength(100)]
    public string City { get; set; } = "";

    [Required, MaxLength(100)]
    public string LicenseNumber { get; set; } = "";

    public HospitalApprovalStatus ApprovalStatus { get; set; }
        = HospitalApprovalStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<BloodInventory> BloodInventories { get; set; }
        = new List<BloodInventory>();

    public ICollection<BloodRequest> BloodRequests { get; set; }
        = new List<BloodRequest>();
}

public class BloodInventory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid HospitalId { get; set; }

    public Hospital? Hospital { get; set; }

    public HospitalBloodGroup BloodGroup { get; set; }

    [Range(0, 100000)]
    public int UnitsAvailable { get; set; }

    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
}

public class BloodRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid HospitalId { get; set; }

    public Hospital? Hospital { get; set; }

    public HospitalBloodGroup BloodGroup { get; set; }

    [Range(1, 10000)]
    public int UnitsRequired { get; set; }

    [Required, MaxLength(100)]
    public string PatientName { get; set; } = "";

    [Required, MaxLength(20)]
    public string ContactNumber { get; set; } = "";

    [Required, MaxLength(250)]
    public string HospitalAddress { get; set; } = "";

    [MaxLength(500)]
    public string Notes { get; set; } = "";

    public HospitalRequestStatus Status { get; set; }
        = HospitalRequestStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}