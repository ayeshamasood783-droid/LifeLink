
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;

namespace LifeLink.Api.Interfaces;

public interface IDonorService
{
    Task<DonorResponseDto> CreateProfileAsync(
        Guid userId,
        DonorRegistrationRequest request);

    Task<DonorResponseDto?> GetProfileAsync(Guid userId);

    Task<DonorResponseDto?> GetDonorByIdAsync(Guid donorId);

    Task<List<DonorResponseDto>> GetAllDonorsAsync(
        BloodGroup? bloodGroup,
        string? city,
        bool? available);

    Task<bool> UpdateProfileAsync(
        Guid userId,
        DonorProfileUpdateRequest request);

    Task<bool> UpdateAvailabilityAsync(
        Guid userId,
        bool isAvailable);

    Task<List<DonationHistoryDto>> GetDonationHistoryAsync(
        Guid userId);
}
