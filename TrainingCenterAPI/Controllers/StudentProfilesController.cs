using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrainingCenterBusinessLayer.DTOs.StudentProfiles;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Common;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentProfilesController : ControllerBase
    {
        private readonly IStudentProfileService _StudentProfileService;
        private readonly IAuthorizationService _authorizationService;

        public StudentProfilesController(IStudentProfileService StudentProfileService, IAuthorizationService authorizationService)
        {
            _StudentProfileService = StudentProfileService;
            _authorizationService = authorizationService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllStudentProfiles([FromQuery] PaginationParams pagination)
        {
            var StudentProfile = await _StudentProfileService.GetAllStudentProfilesAsync(pagination);

            return Ok(StudentProfile);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentProfileById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid student profile id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            var student = await _StudentProfileService.GetStudentProfileByIdAsync(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost(Name = "AddStudentProfile")]
        public async Task<IActionResult> AddNewStudentProfile(CreateStudentProfileDTO studentdto)
        {
            if (!User.IsInRole("Admin"))
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdClaim, out int callerId))
                    return Unauthorized();

                studentdto.StudentId = callerId;
            }

            var authResult = await _authorizationService.AuthorizeAsync(
                User, studentdto.StudentId, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            await _StudentProfileService.AddStudentProfileAsync(studentdto);

            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentProfile(int id, UpdateStudentProfileDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated =
                await _StudentProfileService.UpdateStudentProfileAsync(id, dto);

            if (!updated)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchStudentProfile(int id, PatchStudentProfileDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated = await _StudentProfileService.PatchStudentProfileAsync(id, dto);

            if (!updated)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteStudentProfile(int id)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            bool deleted =
                await _StudentProfileService.DeleteStudentProfileAsync(id);

            if (!deleted)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }
    }
}