using UnniversitySystem_EF_Core.Models;

namespace UnniversitySystem_EF_Core.Services
{
    public interface IStudentService
    {
        void AddStudent(string name, Gender gender, int mark, string email);
        void DeleteStudent(int id);
        List<Student> GetAllStudents();
        Student GetStudentById(int id);
        void UpdateStudentEmail(int id, string newEmail);
        void UpdateStudentMarks(int id, int newMarks);
        void UpdateStudentName(int id, string newName);
    }
}