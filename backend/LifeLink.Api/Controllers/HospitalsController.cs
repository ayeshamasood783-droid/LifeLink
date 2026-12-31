using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LifeLink.Api.Controllers;

[ApiController]
[Route("api/hospitals")]
public class HospitalsController : ControllerBase
{
    private readonly IHospitalService _service;

    public HospitalsController(IHospitalService service)
    {
        _service = service;
    }

    // POST: api/hospitals
    [HttpPost]
    public async Task<IActionResult> Register(
        HospitalRegistrationDto request)
    {
        try
        {
            var hospital = await _service.RegisterAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = hospital.Id },
                hospital);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // GET: api/hospitals
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? city,
        [FromQuery] HospitalApprovalStatus? status)
    {
        var hospitals = await _service.GetAllAsync(city, status);

        return Ok(hospitals);
    }

    // GET: api/hospitals/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var hospital = await _service.GetByIdAsync(id);

        if (hospital == null)
            return NotFound(new { message = "Hospital not found." });

        return Ok(hospital);
    }

    // PUT: api/hospitals/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        HospitalUpdateDto request)
    {
        bool updated = await _service.UpdateAsync(id, request);

        if (!updated)
            return NotFound(new { message = "Hospital not found." });

        return Ok(new { message = "Hospital updated successfully." });
    }

    // DELETE: api/hospitals/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        bool deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Hospital not found." });

        return Ok(new { message = "Hospital deleted successfully." });
    }

    // PATCH: api/hospitals/{id}/approval
    [HttpPatch("{id:guid}/approval")]
    public async Task<IActionResult> UpdateApproval(
        Guid id,
        [FromBody] HospitalApprovalStatus status)
    {
        if (!Enum.IsDefined(status))
            return BadRequest(new { message = "Invalid approval status." });

        bool updated = await _service.UpdateApprovalAsync(id, status);

        if (!updated)
            return NotFound(new { message = "Hospital not found." });

        return Ok(new { message = "Hospital approval updated." });
    }

    // GET: api/hospitals/{id}/inventory
    [HttpGet("{id:guid}/inventory")]
    public async Task<IActionResult> GetInventory(Guid id)
    {
        var inventory = await _service.GetInventoryAsync(id);

        return Ok(inventory);
    }

    // PUT: api/hospitals/{id}/inventory
    [HttpPut("{id:guid}/inventory")]
    public async Task<IActionResult> UpdateInventory(
        Guid id,
        BloodInventoryDto request)
    {
        try
        {
            bool updated = await _service.UpdateInventoryAsync(id, request);

            if (!updated)
                return NotFound(new { message = "Hospital not found." });

            return Ok(new { message = "Inventory updated successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/hospitals/{id}/requests
    [HttpPost("{id:guid}/requests")]
    public async Task<IActionResult> CreateRequest(
        Guid id,
        BloodRequestCreateDto request)
    {
        try
        {
            var requestId = await _service.CreateBloodRequestAsync(
                id, request);

            if (requestId == null)
                return BadRequest(new
                {
                    message = "Hospital does not exist or is not approved."
                });

            return Ok(new
            {
                message = "Blood request created successfully.",
                requestId
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/hospitals/{id}/requests
    [HttpGet("{id:guid}/requests")]
    public async Task<IActionResult> GetRequests(Guid id)
    {
        var requests = await _service.GetBloodRequestsAsync(id);

        return Ok(requests);
    }

    // PATCH: api/hospitals/requests/{requestId}/status
    [HttpPatch("requests/{requestId:guid}/status")]
    public async Task<IActionResult> UpdateRequestStatus(
        Guid requestId,
        [FromBody] HospitalRequestStatus status)
    {
        bool updated = await _service.UpdateBloodRequestStatusAsync(
            requestId, status);

        if (!updated)
            return NotFound(new { message = "Request not found." });

        return Ok(new { message = "Request status updated." });
    }
}
