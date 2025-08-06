using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnniversitySystem_EF_Core.Models;
using UnniversitySystem_EF_Core.Repositories;

namespace UnniversitySystem_EF_Core.Services
{
    public class StudentService
    {
        //to create private field for the StudentRepostriy ...
        private readonly IStudentRepostriy _studentRepository;
        //to create StudentService constructor ...
        public StudentService(IStudentRepostriy studentRepository)
        {
            _studentRepository = studentRepository;
        }
        //to create method to add a new student ...
        public void AddStudent(Student student)
        {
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

    }
}
