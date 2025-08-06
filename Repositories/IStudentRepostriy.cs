using UnniversitySystem_EF_Core.Models;

namespace UnniversitySystem_EF_Core.Repositories
{
    public interface IStudentRepostriy
    {
        void AddStudent(Student student);
        void DeleteStudent(int id);
        List<Student> GetAllStudents();
        Student GetStudentById(int id);
        void UpdateStudentEmail(int id, string newEmail);
        void UpdateStudentMarks(int id, int newMarks);
        void UpdateStudentName(int id, string newName);
    }
}