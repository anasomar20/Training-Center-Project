using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingCenterDataAccess.Common;
using TrainingCenterAPI.Autherizations;
using TrainingCenterBusinessLayer.DTOs.Students;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IAuthorizationService _authorizationService;

        public StudentsController(
            IStudentService studentService,
            IAuthorizationService authorizationService)
        {
            _studentService = studentService;
            _authorizationService = authorizationService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllStudents([FromQuery] PaginationParams pagination)
        {
            var students = await _studentService.GetAllStudentsAsync(pagination);

            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpPost(Name = "AddStudent")]
        [AllowAnonymous]
        public async Task<IActionResult> AddNewStudent(CreateStudentDTO studentdto)
        {
            await _studentService.AddStudentAsync(studentdto);

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated =
                await _studentService.UpdateStudentAsync(id, dto);

            if (!updated)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchStudent(int id, PatchStudentDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            var authResult = await _authorizationService.AuthorizeAsync(
                User, id, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();

            bool updated = await _studentService.PatchStudentAsync(id, dto, User.IsInRole("Admin"));

            if (!updated)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (id < 1)
                return BadRequest("Invalid student id.");

            bool deleted =
                await _studentService.DeleteStudentAsync(id);

            if (!deleted)
                return NotFound($"Student with ID {id} not found.");

            return NoContent();
        }

    }
}
