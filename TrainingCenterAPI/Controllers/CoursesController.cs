using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.Courses;
using TrainingCenterBusinessLayer.Services;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _CourseService;

        public CoursesController(ICourseService CourseService)
        {
            _CourseService = CourseService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCourses([FromQuery] PaginationParams pagination)
        {
            var Courses = await _CourseService.GetAllCoursesAsync(pagination);

            return Ok(Courses);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var Course = await _CourseService.GetCourseByIdAsync(id);

            if (Course == null)
            {
                return NotFound();
            }

            return Ok(Course);
        }

        [HttpPost(Name = "AddCourse")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddNewCourse(CreateCourseDTO dto)
        {
            await _CourseService.AddCourseAsync(dto);

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateCourse(int id, UpdateCourseDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Course id.");

            bool updated =
                await _CourseService.UpdateCourseAsync(id, dto);

            if (!updated)
                return NotFound($"Course with ID {id} not found.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> PatchCourse(int id, PatchCourseDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Course id.");

            bool updated = await _CourseService.PatchCourseAsync(id, dto);

            if (!updated)
                return NotFound($"Course with ID {id} not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Course id.");

            bool deleted =
                await _CourseService.DeleteCourseAsync(id);

            if (!deleted)
                return NotFound($"Course with ID {id} not found.");

            return NoContent();
        }

    }
}
