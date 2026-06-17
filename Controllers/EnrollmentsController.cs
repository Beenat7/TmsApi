using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace TmsApi.Controllers;

/// <summary>
/// Exposes rest endpoints managing course enrollment records.
/// Inheritance from ControllerBase supplies API status response utilities.
/// </summary>
[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    // GET: /api/enrollments
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await enrollmentService.GetAllAsync();
        return Ok(enrollments); // Emits a 200 OK array payload
    }

    // GET: /api/enrollments/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var record = await enrollmentService.GetByIdAsync(id);
        
        // Ternary operator evaluations prevent null responses
        return record is not null ? Ok(record) : NotFound();
    }

    // POST: /api/enrollments
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request)
    {
        var record = await enrollmentService.EnrollAsync(request.StudentId, request.CourseCode);
        
        // Returns a 201 Created status, sets the Location header to the GET endpoint, and returns the record body
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    // DELETE: /api/enrollments/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await enrollmentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(); // 204 indicates success with an empty response body
    }
}

/// <summary>
/// Immutable DTO object used to carry payload parameters from the incoming HTTP request body.
/// </summary>
public record CreateEnrollmentRequest(string StudentId, string CourseCode);