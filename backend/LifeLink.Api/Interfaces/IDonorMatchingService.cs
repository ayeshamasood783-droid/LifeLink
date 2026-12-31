
using LifeLink.Api.DTOs;

namespace LifeLink.Api.Interfaces;

public interface IDonorMatchingService
{
    Task<MatchingResponseDto> FindMatchingDonorsAsync(
        MatchingRequestDto request);
}
