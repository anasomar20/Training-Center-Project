using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingCenterDataAccess.Common;
using TrainingCenterBusinessLayer.DTOs.Instructors;
using TrainingCenterBusinessLayer.Services;
using TrainingCenterBusinessLayer.Services.Interfaces;
using TrainingCenterDataAccess.Entities;

namespace TrainingCenterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstructorsController : ControllerBase
    {
        private readonly IInstructorService _InstructorService;

        public InstructorsController(IInstructorService InstructorService)
        {
            _InstructorService = InstructorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInstructors([FromQuery] PaginationParams pagination)
        {
            var Instructors = await _InstructorService.GetAllInstructorsAsync(pagination);

            return Ok(Instructors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInstructorById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid instructor id.");

            var Instructor = await _InstructorService.GetInstructorByIdAsync(id);

            if (Instructor == null)
            {
                return NotFound();
            }

            return Ok(Instructor);
        }

        [HttpPost(Name = "AddInstructor")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AddNewInstructor(CreateInstructorDTO dto)
        {
            await _InstructorService.AddInstructorAsync(dto);

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateInstructor(int id, UpdateInstructorDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Instructor id.");

            bool updated =
                await _InstructorService.UpdateInstructorAsync(id, dto);

            if (!updated)
                return NotFound($"Instructor with ID {id} not found.");

            return NoContent();
        }

        [HttpPatch("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> PatchInstructor(int id, PatchInstructorDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid Instructor id.");

            bool updated = await _InstructorService.PatchInstructorAsync(id, dto);

            if (!updated)
                return NotFound($"Instructor with ID {id} not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Instructor id.");

            bool deleted =
                await _InstructorService.DeleteInstructorAsync(id);

            if (!deleted)
                return NotFound($"Instructor with ID {id} not found.");

            return NoContent();
        }
    }
}
