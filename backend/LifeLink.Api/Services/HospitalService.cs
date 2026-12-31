using LifeLink.Api.Data;
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LifeLink.Api.Services;

public class HospitalService : IHospitalService
{
    private readonly LifeLinkDbContext _db;

    public HospitalService(LifeLinkDbContext db)
    {
        _db = db;
    }

    // Register a new hospital
    public async Task<HospitalResponseDto> RegisterAsync(
        HospitalRegistrationDto request)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        bool exists = await _db.Hospitals.AnyAsync(h =>
            h.Email == email ||
            h.LicenseNumber == request.LicenseNumber.Trim());

        if (exists)
            throw new InvalidOperationException(
                "Hospital email or license already exists.");

        var hospital = new Hospital
        {
            Name = request.Name.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            LicenseNumber = request.LicenseNumber.Trim(),
            ApprovalStatus = HospitalApprovalStatus.Pending
        };

        _db.Hospitals.Add(hospital);
        await _db.SaveChangesAsync();

        return ToDto(hospital);
    }

    // Get all hospitals, with optional filters
    public async Task<List<HospitalResponseDto>> GetAllAsync(
        string? city,
        HospitalApprovalStatus? status)
    {
        var query = _db.Hospitals.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
        {
            string search = city.Trim().ToLower();

            query = query.Where(h =>
                h.City.ToLower().Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(h =>
                h.ApprovalStatus == status.Value);
        }

        return await query
            .OrderBy(h => h.Name)
            .Select(h => new HospitalResponseDto
            {
                Id = h.Id,
                Name = h.Name,
                Email = h.Email,
                Phone = h.Phone,
                Address = h.Address,
                City = h.City,
                LicenseNumber = h.LicenseNumber,
                ApprovalStatus = h.ApprovalStatus,
                CreatedAtUtc = h.CreatedAtUtc
            })
            .ToListAsync();
    }

    // Get hospital by ID
    public async Task<HospitalResponseDto?> GetByIdAsync(Guid id)
    {
        var hospital = await _db.Hospitals
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == id);

        return hospital == null ? null : ToDto(hospital);
    }

    // Update hospital
    public async Task<bool> UpdateAsync(
        Guid id,
        HospitalUpdateDto request)
    {
        var hospital = await _db.Hospitals.FindAsync(id);

        if (hospital == null)
            return false;

        hospital.Name = request.Name.Trim();
        hospital.Phone = request.Phone.Trim();
        hospital.Address = request.Address.Trim();
        hospital.City = request.City.Trim();

        await _db.SaveChangesAsync();

        return true;
    }

    // Delete hospital
    public async Task<bool> DeleteAsync(Guid id)
    {
        var hospital = await _db.Hospitals
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hospital == null)
            return false;

        _db.Hospitals.Remove(hospital);
        await _db.SaveChangesAsync();

        return true;
    }

    // Approve or reject hospital
    public async Task<bool> UpdateApprovalAsync(
        Guid id,
        HospitalApprovalStatus status)
    {
        var hospital = await _db.Hospitals.FindAsync(id);

        if (hospital == null)
            return false;

        hospital.ApprovalStatus = status;

        await _db.SaveChangesAsync();

        return true;
    }

    // Get blood inventory
    public async Task<List<BloodInventoryDto>> GetInventoryAsync(
        Guid hospitalId)
    {
        return await _db.BloodInventories
            .AsNoTracking()
            .Where(i => i.HospitalId == hospitalId)
            .Select(i => new BloodInventoryDto
            {
                BloodGroup = i.BloodGroup,
                UnitsAvailable = i.UnitsAvailable
            })
            .ToListAsync();
    }

    // Add or update blood inventory
    public async Task<bool> UpdateInventoryAsync(
        Guid hospitalId,
        BloodInventoryDto request)
    {
        bool hospitalExists = await _db.Hospitals
            .AnyAsync(h => h.Id == hospitalId);

        if (!hospitalExists)
            return false;

        if (!Enum.IsDefined(request.BloodGroup))
            throw new InvalidOperationException(
                "Invalid blood group.");

        var inventory = await _db.BloodInventories
            .FirstOrDefaultAsync(i =>
                i.HospitalId == hospitalId &&
                i.BloodGroup == request.BloodGroup);

        if (inventory == null)
        {
            inventory = new BloodInventory
            {
                HospitalId = hospitalId,
                BloodGroup = request.BloodGroup,
                UnitsAvailable = request.UnitsAvailable
            };

            _db.BloodInventories.Add(inventory);
        }
        else
        {
            inventory.UnitsAvailable = request.UnitsAvailable;
            inventory.LastUpdatedUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        return true;
    }

    // Create blood request
    public async Task<Guid?> CreateBloodRequestAsync(
        Guid hospitalId,
        BloodRequestCreateDto request)
    {
        var hospital = await _db.Hospitals
            .FirstOrDefaultAsync(h =>
                h.Id == hospitalId &&
                h.ApprovalStatus == HospitalApprovalStatus.Approved);

        if (hospital == null)
            return null;

        if (!Enum.IsDefined(request.BloodGroup))
            throw new InvalidOperationException(
                "Invalid blood group.");

        var bloodRequest = new BloodRequest
        {
            HospitalId = hospitalId,
            BloodGroup = request.BloodGroup,
            UnitsRequired = request.UnitsRequired,
            PatientName = request.PatientName.Trim(),
            ContactNumber = request.ContactNumber.Trim(),
            HospitalAddress = request.HospitalAddress.Trim(),
            Notes = request.Notes.Trim(),
            Status = HospitalRequestStatus.Pending
        };

        _db.BloodRequests.Add(bloodRequest);

        await _db.SaveChangesAsync();

        return bloodRequest.Id;
    }

    // Get requests made by a hospital
    public async Task<List<BloodRequest>> GetBloodRequestsAsync(
        Guid hospitalId)
    {
        return await _db.BloodRequests
            .AsNoTracking()
            .Where(r => r.HospitalId == hospitalId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();
    }

    // Update blood request status
    public async Task<bool> UpdateBloodRequestStatusAsync(
        Guid requestId,
        HospitalRequestStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidOperationException(
                "Invalid request status.");

        var request = await _db.BloodRequests
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            return false;

        request.Status = status;

        await _db.SaveChangesAsync();

        return true;
    }

    // Convert database entity into response DTO
    private static HospitalResponseDto ToDto(Hospital hospital)
    {
        return new HospitalResponseDto
        {
            Id = hospital.Id,
            Name = hospital.Name,
            Email = hospital.Email,
            Phone = hospital.Phone,
            Address = hospital.Address,
            City = hospital.City,
            LicenseNumber = hospital.LicenseNumber,
            ApprovalStatus = hospital.ApprovalStatus,
            CreatedAtUtc = hospital.CreatedAtUtc
        };
    }
}
