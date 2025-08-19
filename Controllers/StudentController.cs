using APICodefirstonetomany.Interface;
using APICodefirstonetomany.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APICodefirstonetomany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _studentService;

        public StudentController(IStudent studentService)
        {
            _studentService = studentService;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            var students = await _studentService.GetAllStududents();
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentById(id);
            if (student == null)
                return NotFound(new { Message = $"Student with ID {id} not found." });
            return Ok(student);
        }
        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent(Student student)
        {
            var createdStudent = await _studentService.AddStudent(student);
            return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.StudentId }, createdStudent);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> UpdateStudent(int id, Student student)
        {
            var updatedStudent = await _studentService.UpdateStudent(id, student);
            if (updatedStudent == null)
                return NotFound(new { Message = $"Student with ID {id} not found." });

            return Ok(updatedStudent);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Student>> DeleteStudent(int id)
        {
            var deletedStudent = await _studentService.DeleteStudent(id);

            if (deletedStudent == null)
                return NotFound(new { Message = $"Student with ID {id} not found." });

            return Ok(new { Message = "Student deleted successfully.", DeletedStudent = deletedStudent });
        }




    }
}
