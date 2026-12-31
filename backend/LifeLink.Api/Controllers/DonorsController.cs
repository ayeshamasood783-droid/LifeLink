
using System.Security.Claims;
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LifeLink.Api.Controllers;

[ApiController]
[Route("api/donors")]
[Authorize]
public class DonorsController : ControllerBase
{
    private readonly IDonorService _donorService;

    public DonorsController(IDonorService donorService)
    {
        _donorService = donorService;
    }

    private Guid GetCurrentUserId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(id, out var userId))
            throw new UnauthorizedAccessException();

        return userId;
    }

    // GET: api/donors
    // Hospitals, medical staff and administrators can search donors.
    [HttpGet]
    [Authorize(Roles = "Hospital,MedicalStaff,Admin")]
    public async Task<IActionResult> GetAll(
        [FromQuery] BloodGroup? bloodGroup,
        [FromQuery] string? city,
        [FromQuery] bool? available)
    {
        var donors = await _donorService.GetAllDonorsAsync(
            bloodGroup, city, available);

        return Ok(donors);
    }

    // GET: api/donors/{id}
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Hospital,MedicalStaff,Admin")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var donor = await _donorService.GetDonorByIdAsync(id);

        if (donor == null)
            return NotFound(new { message = "Donor not found." });

        return Ok(donor);
    }

    // GET: api/donors/me
    [HttpGet("me")]
    [Authorize(Roles = "Donor")]
    public async Task<IActionResult> GetMyProfile()
    {
        var donor = await _donorService.GetProfileAsync(
            GetCurrentUserId());

        if (donor == null)
            return NotFound(new { message = "Donor profile not found." });

        return Ok(donor);
    }

    // PUT: api/donors/me
    [HttpPut("me")]
    [Authorize(Roles = "Donor")]
    public async Task<IActionResult> UpdateMyProfile(
        DonorProfileUpdateRequest request)
    {
        var updated = await _donorService.UpdateProfileAsync(
            GetCurrentUserId(), request);

        if (!updated)
            return NotFound(new { message = "Donor profile not found." });

        return Ok(new
        {
            message = "Profile updated successfully."
        });
    }

    // PATCH: api/donors/me/availability
    [HttpPatch("me/availability")]
    [Authorize(Roles = "Donor")]
    public async Task<IActionResult> UpdateAvailability(
        AvailabilityRequest request)
    {
        var updated = await _donorService.UpdateAvailabilityAsync(
            GetCurrentUserId(), request.IsAvailable);

        if (!updated)
            return NotFound(new { message = "Donor profile not found." });

        return Ok(new
        {
            message = "Availability updated successfully.",
            request.IsAvailable
        });
    }

    // GET: api/donors/me/donations
    [HttpGet("me/donations")]
    [Authorize(Roles = "Donor")]
    public async Task<IActionResult> GetMyDonationHistory()
    {
        var history = await _donorService.GetDonationHistoryAsync(
            GetCurrentUserId());

        return Ok(history);
    }
}
