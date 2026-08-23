using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrainingCenterBusinessLayer.DTOs.Enrollments;
using TrainingCenterBusinessLayer.Services;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Common;

namespace TrainingCenterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _EnrollmentService;
        private readonly IAuthorizationService _authorizationService;

        public EnrollmentsController(IEnrollmentService EnrollmentService, IAuthorizationService authorizationService)
        {
            _EnrollmentService = EnrollmentService;
            _authorizationService = authorizationService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllEnrollments([FromQuery] PaginationParams pagination)
        {
            var enrollments = await _EnrollmentService.GetAllEnrollmentsAsync(pagination);

            return Ok(enrollments);
        }


        [HttpGet("my")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var userType = User.FindFirstValue("user_type");
            if (userType != "Student")
                return Forbid();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int studentId))
                return Unauthorized();

            var enrollments = await _EnrollmentService.GetEnrollmentsByStudentIdAsync(studentId);
            return Ok(enrollments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEnrollmentById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Enrollment id.");

            var enrollment = await _EnrollmentService.GetEnrollmentByIdAsync(id);

            if (enrollment == null)
                return NotFound();

            var authResult = await _authorizationService.AuthorizeAsync(
                User, enrollment.StudentId, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(enrollment);
        }

        [HttpPost(Name = "AddEnrollment")]
        public async Task<IActionResult> AddNewEnrollment(CreateEnrollmentDTO Enrollmentdto)
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                User, Enrollmentdto.StudentId, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            await _EnrollmentService.AddEnrollmentAsync(Enrollmentdto, User.IsInRole("Admin"));

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, UpdateEnrollmentDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Enrollment id.");

            var existing = await _EnrollmentService.GetEnrollmentByIdAsync(id);
            if (existing == null)
                return NotFound($"Enrollment with ID {id} not found.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, existing.StudentId, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated = await _EnrollmentService.UpdateEnrollmentAsync(id, dto, User.IsInRole("Admin"));

            if (!updated)
                return NotFound($"Enrollment with ID {id} not found.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchEnrollment(int id, PatchEnrollmentDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Enrollment id.");

            var existing = await _EnrollmentService.GetEnrollmentByIdAsync(id);
            if (existing == null)
                return NotFound($"Enrollment with ID {id} not found.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, existing.StudentId, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated = await _EnrollmentService.PatchEnrollmentAsync(id, dto, User.IsInRole("Admin"));

            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Enrollment id.");

            bool deleted =
                await _EnrollmentService.DeleteEnrollmentAsync(id);

            if (!deleted)
                return NotFound($"Enrollment with ID {id} not found.");

            return NoContent();
        }

    }
}