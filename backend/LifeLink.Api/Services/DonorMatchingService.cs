
using LifeLink.Api.Algorithms;
using LifeLink.Api.Data;
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LifeLink.Api.Services;

public class DonorMatchingService : IDonorMatchingService
{
    private readonly LifeLinkDbContext _db;

    public DonorMatchingService(LifeLinkDbContext db)
    {
        _db = db;
    }

    public async Task<MatchingResponseDto> FindMatchingDonorsAsync(
        MatchingRequestDto request)
    {
        // 1. Validate request

        string recipient = Normalize(request.RecipientBloodGroup);

        if (!ValidBloodGroup(recipient))
            throw new ArgumentException("Invalid recipient blood group.");

        if (request.HospitalLatitude < -90 ||
            request.HospitalLatitude > 90 ||
            request.HospitalLongitude < -180 ||
            request.HospitalLongitude > 180)
            throw new ArgumentException("Invalid hospital coordinates.");

        if (request.MaxDistanceKm <= 0 ||
            request.MaxDistanceKm > 500)
            throw new ArgumentException("Search radius must be between 0 and 500 km.");

        // 2. Retrieve available and approved donors

        var donors = await _db.Donors
            .AsNoTracking()
            .Where(d =>
                d.IsAvailable &&
                d.VerificationStatus == VerificationStatus.Approved)
            .Select(d => new DonorData
            {
                Id = d.Id,
                Name = d.User!.FullName,
                BloodGroup = d.BloodGroup.ToString(),
                City = d.City,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                IsAvailable = d.IsAvailable
            })
            .ToListAsync();

        // 3. Organize donors using custom Hash Table

        DonorHashTable<List<DonorData>> hashTable =
            new DonorHashTable<List<DonorData>>();

        foreach (var donor in donors)
        {
            string group = Normalize(donor.BloodGroup);

            if (!hashTable.Search(group, out var groupDonors))
            {
                groupDonors = new List<DonorData>();
                hashTable.Insert(group, groupDonors);
            }

            groupDonors.Add(donor);
        }

        // 4. Get compatible donors from the Hash Table

        List<DonorData> compatibleDonors = new();

        string[] bloodGroups =
        {
            "O-", "O+", "A-", "A+",
            "B-", "B+", "AB-", "AB+"
        };

        foreach (string group in bloodGroups)
        {
            if (BloodCompatibility.IsCompatible(group, recipient) &&
                hashTable.Search(group, out var groupDonors))
            {
                compatibleDonors.AddRange(groupDonors);
            }
        }

        // 5. Calculate direct distances and filter by radius

        var nearbyDonors = new List<DonorCandidate>();

        foreach (var donor in compatibleDonors)
        {
            double distance = DistanceCalculator.Calculate(
                request.HospitalLatitude,
                request.HospitalLongitude,
                donor.Latitude,
                donor.Longitude);

            if (distance <= request.MaxDistanceKm)
            {
                nearbyDonors.Add(new DonorCandidate
                {
                    Donor = donor,
                    DirectDistance = distance
                });
            }
        }

        // 6. Build location graph

        LocationGraph graph = new LocationGraph();

        string hospitalNode = "HOSPITAL";

        graph.AddLocation(hospitalNode);

        foreach (var candidate in nearbyDonors)
        {
            string donorNode = candidate.Donor.Id.ToString();

            graph.AddLocation(donorNode);
        }

        // Connect locations when their straight-line separation
        // is within the simplified 5 km proximity threshold.

        const double maxConnectionKm = 5;

        for (int i = 0; i < nearbyDonors.Count; i++)
        {
            var first = nearbyDonors[i];

            double hospitalDistance = first.DirectDistance;

            if (hospitalDistance <= maxConnectionKm)
            {
                graph.AddConnection(
                    hospitalNode,
                    first.Donor.Id.ToString(),
                    hospitalDistance);
            }

            for (int j = i + 1; j < nearbyDonors.Count; j++)
            {
                var second = nearbyDonors[j];

                double distance = DistanceCalculator.Calculate(
                    first.Donor.Latitude,
                    first.Donor.Longitude,
                    second.Donor.Latitude,
                    second.Donor.Longitude);

                if (distance <= maxConnectionKm)
                {
                    graph.AddConnection(
                        first.Donor.Id.ToString(),
                        second.Donor.Id.ToString(),
                        distance);
                }
            }
        }

        // 7. Apply Dijkstra's algorithm

        var shortestPaths =
            DijkstraAlgorithm.FindShortestPaths(
                graph, hospitalNode);

        // 8. Insert candidates into Min Heap

        MinHeap<DonorCandidate> heap = new MinHeap<DonorCandidate>();

        foreach (var candidate in nearbyDonors)
        {
            string id = candidate.Donor.Id.ToString();

            if (shortestPaths.TryGetValue(id, out double routeDistance))
            {
                candidate.FinalDistance = routeDistance;
                candidate.DistanceMethod = "Proximity graph (Dijkstra)";
            }
            else
            {
                // No connected graph route: use Haversine distance.
                candidate.FinalDistance = candidate.DirectDistance;
                candidate.DistanceMethod = "Haversine fallback";
            }

            heap.Insert(candidate, candidate.FinalDistance);
        }

        // 9. Extract donors in nearest-first order

        List<MatchedDonorDto> results = new();

        int rank = 1;

        while (heap.Count > 0)
        {
            var candidate = heap.RemoveMin();

            results.Add(new MatchedDonorDto
            {
                DonorId = candidate.Donor.Id,
                DonorName = candidate.Donor.Name,
                BloodGroup = Normalize(candidate.Donor.BloodGroup),
                City = candidate.Donor.City,
                DistanceKm = Math.Round(candidate.FinalDistance, 2),
                DirectDistanceKm = Math.Round(
                    candidate.DirectDistance, 2),
                IsAvailable = candidate.Donor.IsAvailable,
                Rank = rank++,
                DistanceMethod = candidate.DistanceMethod
            });
        }

        return new MatchingResponseDto
        {
            RequestedBloodGroup = recipient,
            TotalCompatibleDonors = results.Count,
            Donors = results
        };
    }

    private static string Normalize(string group)
    {
        return group.Trim()
            .Replace("Positive", "+", StringComparison.OrdinalIgnoreCase)
            .Replace("Negative", "-", StringComparison.OrdinalIgnoreCase)
            .Replace(" ", "")
            .ToUpperInvariant();
    }

    private static bool ValidBloodGroup(string group)
    {
        return new[]
        {
            "O-", "O+", "A-", "A+",
            "B-", "B+", "AB-", "AB+"
        }.Contains(group);
    }

    private class DonorData
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "";

        public string BloodGroup { get; set; } = "";

        public string City { get; set; } = "";

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public bool IsAvailable { get; set; }
    }

    private class DonorCandidate
    {
        public DonorData Donor { get; set; } = new();

        public double DirectDistance { get; set; }

        public double FinalDistance { get; set; }

        public string DistanceMethod { get; set; } = "";
    }
}
