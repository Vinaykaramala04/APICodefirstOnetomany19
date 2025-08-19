using APICodefirstonetomany.Interface;
using APICodefirstonetomany.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APICodefirstonetomany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacher _teacherService;

        public TeacherController(ITeacher teacherService)
        {
            _teacherService = teacherService;
        }

        // GET: api/Teacher
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Teacher>>> GetTeachers()
        {
            var teachers = await _teacherService.GetAllTeachers();
            return Ok(teachers);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Teacher>> GetTeacherById(int id)
        {
            var teacher = await _teacherService.GetTeacherById(id);

            if (teacher == null)
                return NotFound(new { Message = $"Teacher with ID {id} not found." });

            return Ok(teacher);
        }
    }
}

