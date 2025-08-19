using APICodefirstonetomany.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APICodefirstonetomany.Interface
{
    public interface IStudent
    {
        Task<IEnumerable<Student>> GetAllStududents();
        Task<Student?> GetStudentById(int id);
        Task<Student> AddStudent(Student student);
        Task<Student?> UpdateStudent(int id, Student student);
        Task<Student?> DeleteStudent(int id);
    }
}
