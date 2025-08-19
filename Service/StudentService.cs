using APICodefirstonetomany.Data;
using APICodefirstonetomany.Interface;
using APICodefirstonetomany.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APICodefirstonetomany.Service
{
    public class StudentService : IStudent
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> AddStudent(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return null;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<IEnumerable<Student>> GetAllStududents()
        {
            return await _context.Students
                .Include(s => s.Teacher)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.Students
                .Include(s => s.Teacher)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<Student?> UpdateStudent(int id, Student student)
        {
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
                return null;

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.TeacherId = student.TeacherId;

            await _context.SaveChangesAsync();
            return existingStudent;
        }
    }
}