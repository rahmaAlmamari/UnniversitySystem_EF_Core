using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnniversitySystem_EF_Core.Models;
using UnniversitySystem_EF_Core.Repositories;

namespace UnniversitySystem_EF_Core.Services
{
    public class StudentService : IStudentService
    {
        //to create private field for the StudentRepostriy ...
        private readonly IStudentRepostriy _studentRepository;
        //to create StudentService constructor ...
        public StudentService(IStudentRepostriy studentRepository)
        {
            _studentRepository = studentRepository;
        }
        //to create method to add a new student ...
        public void AddStudent(string name, Gender gender, int mark, string email)
        {
            //to create a new student object ...
            Student student = new Student();
            student.StudentName = name;
            student.StudentEmail = email;
            student.StudentMarkes = mark;
            student.StudentGender = gender;
            _studentRepository.AddStudent(student);
        }
        //to create method to get all students ...
        public List<Student> GetAllStudents()
        {
            return _studentRepository.GetAllStudents();
        }
        //to create method to get a student by id ...
        public Student GetStudentById(int id)
        {
            return _studentRepository.GetStudentById(id);
        }
        //to create method to update a student name ...
        public void UpdateStudentName(int id, string newName)
        {
            _studentRepository.UpdateStudentName(id, newName);
        }
        //to create method to update a student marks ...
        public void UpdateStudentMarks(int id, int newMarks)
        {
            _studentRepository.UpdateStudentMarks(id, newMarks);
        }
        //to create method to update a student email ...
        public void UpdateStudentEmail(int id, string newEmail)
        {
            _studentRepository.UpdateStudentEmail(id, newEmail);
        }
        //to create method to delete a student by id ...
        public void DeleteStudent(int id)
        {
            _studentRepository.DeleteStudent(id);
        }

    }
}
