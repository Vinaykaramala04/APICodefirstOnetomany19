using APICodefirstonetomany.Data;
using APICodefirstonetomany.Interface;
using APICodefirstonetomany.Models;
using Microsoft.EntityFrameworkCore;

namespace APICodefirstonetomany.Service
{
    public class TeacherService : ITeacher
    {
        private readonly AppDbContext _context;

        public TeacherService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Teacher>> GetAllTeachers()
        {
            return await _context.Teachers
                .Include(t => t.Students) // Include Students navigation property
                .ToListAsync();
        }
        public async Task<Teacher?> GetTeacherById(int id)
        {
            return await _context.Teachers
                .Include(t => t.Students) // Load related students
                .FirstOrDefaultAsync(t => t.TeacherId == id);
        }
    }
}
