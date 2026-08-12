using Microsoft.AspNetCore.Mvc;
using PulseNet.Api.DTOs;
using PulseNet.Api.Models;

namespace PulseNet.Api.Controllers
{
    [ApiController]
    [Route("api/v1/emergency-requests")]
    public class EmergencyController : ControllerBase
    {
        // In-memory list for initial testing (PostgreSQL DB integration is done later)
        private static readonly List<EmergencyRequest> EmergencyRequests = new();

        // 1. Submit Voice Triage from Mobile App (Student 1)
        [HttpPost]
        public IActionResult CreateEmergencyRequest([FromBody] CreateEmergencyRequestDto dto)
        {
            var newRequest = new EmergencyRequest
            {
                ParamedicId = dto.ParamedicId,
                AmbulanceNumber = dto.AmbulanceNumber,
                RawVoiceText = dto.RawVoiceText,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Status = "Pending_AI",
                CreatedAt = DateTime.UtcNow
            };

            EmergencyRequests.Add(newRequest);

            return CreatedAtAction(nameof(GetEmergencyRequestById), new { id = newRequest.Id }, newRequest);
        }

        // 2. Get Request Details by ID
        [HttpGet("{id:guid}")]
        public IActionResult GetEmergencyRequestById(Guid id)
        {
            var request = EmergencyRequests.FirstOrDefault(r => r.Id == id);
            if (request == null)
            {
                return NotFound(new { message = "Emergency request not found" });
            }

            return Ok(request);
        }

        // 3. List All Active Emergency Requests (For React Dashboard View)
        [HttpGet("active")]
        public IActionResult GetActiveRequests()
        {
            var activeRequests = EmergencyRequests
                .Where(r => r.Status != "Completed")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return Ok(activeRequests);
        }

        // 4. Update Live GPS Location
        [HttpPost("{id:guid}/location")]
        public IActionResult UpdateLocation(Guid id, [FromBody] LocationUpdateDto locationDto)
        {
            var request = EmergencyRequests.FirstOrDefault(r => r.Id == id);
            if (request == null)
            {
                return NotFound(new { message = "Emergency request not found" });
            }

            request.Latitude = locationDto.Latitude;
            request.Longitude = locationDto.Longitude;
            request.UpdatedAt = DateTime.UtcNow;

            return Ok(new { message = "Location updated successfully", request.Latitude, request.Longitude });
        }
    }

    public class LocationUpdateDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}