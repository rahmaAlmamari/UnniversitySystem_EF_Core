using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnniversitySystem_EF_Core.Models;

namespace UnniversitySystem_EF_Core.Repositories
{
    public class StudentRepostriy : IStudentRepostriy
    {
        //to create private field for the DbContext ...
        private readonly UniversityDbContext _context;
        //to create StudentRepostriy constructor ...
        public StudentRepostriy(UniversityDbContext context)
        {
            _context = context;
        }
        //to create method to add a new student ...
        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        //to create method to get all students ...
        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }
        //to create method to get a student by id ...
        public Student GetStudentById(int id)
        {
            return _context.Students.FirstOrDefault(s => s.StudentId == id);
        }
        //to create method to update a student name ...
        public void UpdateStudentName(int id, string newName)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.StudentName = newName;
                _context.SaveChanges();
            }
        }
        //to create method to update a student makes ...
        public void UpdateStudentMarks(int id, int newMarks)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.StudentMarkes = newMarks;
                _context.SaveChanges();
            }
        }
        //to create method to update a student email ...
        public void UpdateStudentEmail(int id, string newEmail)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.StudentEmail = newEmail;
                _context.SaveChanges();
            }
        }
        //to create method to delete a student by id ...
        public void DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }


    }
}
