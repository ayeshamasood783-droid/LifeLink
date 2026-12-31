using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;

namespace LifeLink.Api.Interfaces;

public interface IHospitalService
{
    Task<HospitalResponseDto> RegisterAsync(
        HospitalRegistrationDto request);

    Task<List<HospitalResponseDto>> GetAllAsync(
        string? city,
        HospitalApprovalStatus? status);

    Task<HospitalResponseDto?> GetByIdAsync(Guid id);

    Task<bool> UpdateAsync(
        Guid id,
        HospitalUpdateDto request);

    Task<bool> DeleteAsync(Guid id);

    Task<bool> UpdateApprovalAsync(
        Guid id,
        HospitalApprovalStatus status);

    Task<List<BloodInventoryDto>> GetInventoryAsync(
        Guid hospitalId);

    Task<bool> UpdateInventoryAsync(
        Guid hospitalId,
        BloodInventoryDto request);

    Task<Guid?> CreateBloodRequestAsync(
        Guid hospitalId,
        BloodRequestCreateDto request);

    Task<List<BloodRequest>> GetBloodRequestsAsync(
        Guid hospitalId);

    Task<bool> UpdateBloodRequestStatusAsync(
        Guid requestId,
        HospitalRequestStatus status);
}