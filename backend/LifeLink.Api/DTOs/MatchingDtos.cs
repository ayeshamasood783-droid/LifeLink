
namespace LifeLink.Api.DTOs;

public class MatchingRequestDto
{
    public string RecipientBloodGroup { get; set; } = "";

    public double HospitalLatitude { get; set; }

    public double HospitalLongitude { get; set; }

    public double MaxDistanceKm { get; set; } = 50;
}

public class MatchedDonorDto
{
    public Guid DonorId { get; set; }

    public string DonorName { get; set; } = "";

    public string BloodGroup { get; set; } = "";

    public string City { get; set; } = "";

    public double DistanceKm { get; set; }

    public double DirectDistanceKm { get; set; }

    public bool IsAvailable { get; set; }

    public int Rank { get; set; }

    public string DistanceMethod { get; set; } = "";
}

public class MatchingResponseDto
{
    public string RequestedBloodGroup { get; set; } = "";

    public int TotalCompatibleDonors { get; set; }

    public List<MatchedDonorDto> Donors { get; set; } = new();
}
