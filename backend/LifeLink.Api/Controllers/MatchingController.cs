
using LifeLink.Api.DTOs;
using LifeLink.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LifeLink.Api.Controllers;

[ApiController]
[Route("api/matching")]
[Authorize(Roles = "Hospital,Admin")]
public class MatchingController : ControllerBase
{
    private readonly IDonorMatchingService _matchingService;

    public MatchingController(
        IDonorMatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    // POST: api/matching/find-donors

    [HttpPost("find-donors")]
    public async Task<IActionResult> FindDonors(
        MatchingRequestDto request)
    {
        try
        {
            var result =
                await _matchingService.FindMatchingDonorsAsync(request);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}
