
using LifeLink.Api.Data;
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LifeLink.Api.Services;

public class DonorService : IDonorService
{
    private readonly LifeLinkDbContext _db;

    public DonorService(LifeLinkDbContext db)
    {
        _db = db;
    }

    public async Task<DonorResponseDto> CreateProfileAsync(
        Guid userId,
        DonorRegistrationRequest request)
    {
        var user = await _db.Users.FindAsync(userId);

        if (user == null || user.Role != UserRole.Donor)
            throw new InvalidOperationException("Donor account not found.");

        var existing = await _db.Donors
            .AnyAsync(d => d.UserId == userId);

        if (existing)
            throw new InvalidOperationException(
                "Donor profile already exists.");

        var donor = new Donor
        {
            UserId = userId,
            BloodGroup = request.BloodGroup,
            Phone = request.Phone.Trim(),
            City = request.City.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsAvailable = true,
            VerificationStatus = VerificationStatus.Pending
        };

        _db.Donors.Add(donor);
        await _db.SaveChangesAsync();

        return await GetProfileAsync(userId)
            ?? throw new InvalidOperationException(
                "Unable to load created donor profile.");
    }

    public async Task<DonorResponseDto?> GetProfileAsync(Guid userId)
    {
        return await _db.Donors
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => new DonorResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.User!.FullName,
                Email = d.User.Email,
                BloodGroup = d.BloodGroup,
                Phone = d.Phone,
                City = d.City,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                IsAvailable = d.IsAvailable,
                VerificationStatus = d.VerificationStatus,
                LastDonationAtUtc = d.LastDonationAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DonorResponseDto?> GetDonorByIdAsync(
        Guid donorId)
    {
        return await _db.Donors
            .AsNoTracking()
            .Where(d => d.Id == donorId)
            .Select(d => new DonorResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.User!.FullName,
                Email = d.User.Email,
                BloodGroup = d.BloodGroup,
                Phone = d.Phone,
                City = d.City,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                IsAvailable = d.IsAvailable,
                VerificationStatus = d.VerificationStatus,
                LastDonationAtUtc = d.LastDonationAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<DonorResponseDto>> GetAllDonorsAsync(
        BloodGroup? bloodGroup,
        string? city,
        bool? available)
    {
        var query = _db.Donors.AsNoTracking().AsQueryable();

        if (bloodGroup.HasValue)
            query = query.Where(d => d.BloodGroup == bloodGroup);

        if (!string.IsNullOrWhiteSpace(city))
        {
            var searchCity = city.Trim().ToLower();
            query = query.Where(d =>
                d.City.ToLower().Contains(searchCity));
        }

        if (available.HasValue)
            query = query.Where(d =>
                d.IsAvailable == available.Value);

        return await query
            .OrderBy(d => d.User!.FullName)
            .Select(d => new DonorResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.User!.FullName,
                Email = d.User.Email,
                BloodGroup = d.BloodGroup,
                Phone = d.Phone,
                City = d.City,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                IsAvailable = d.IsAvailable,
                VerificationStatus = d.VerificationStatus,
                LastDonationAtUtc = d.LastDonationAtUtc
            })
            .ToListAsync();
    }

    public async Task<bool> UpdateProfileAsync(
        Guid userId,
        DonorProfileUpdateRequest request)
    {
        var donor = await _db.Donors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (donor == null)
            return false;

        donor.Phone = request.Phone.Trim();
        donor.City = request.City.Trim();
        donor.Latitude = request.Latitude;
        donor.Longitude = request.Longitude;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAvailabilityAsync(
        Guid userId,
        bool isAvailable)
    {
        var donor = await _db.Donors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (donor == null)
            return false;

        donor.IsAvailable = isAvailable;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<DonationHistoryDto>>
        GetDonationHistoryAsync(Guid userId)
    {
        var donorId = await _db.Donors
            .Where(d => d.UserId == userId)
            .Select(d => (Guid?)d.Id)
            .FirstOrDefaultAsync();

        if (donorId == null)
            return [];

        return await _db.DonationHistories
            .AsNoTracking()
            .Where(h => h.DonorId == donorId.Value)
            .OrderByDescending(h => h.DonationDateUtc)
            .Select(h => new DonationHistoryDto
            {
                Id = h.Id,
                DonationDateUtc = h.DonationDateUtc,
                UnitsDonated = h.UnitsDonated,
                Notes = h.Notes
            })
            .ToListAsync();
    }
}
