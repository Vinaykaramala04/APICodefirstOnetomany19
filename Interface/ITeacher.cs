using APICodefirstonetomany.Models;

namespace APICodefirstonetomany.Interface
{
    public interface ITeacher
    {
        Task<IEnumerable<Teacher>> GetAllTeachers();
        Task<Teacher> GetTeacherById(int id);
    }
}
