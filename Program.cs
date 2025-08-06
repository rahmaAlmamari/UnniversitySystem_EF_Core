using UnniversitySystem_EF_Core.Helper;
using UnniversitySystem_EF_Core.Models;
using UnniversitySystem_EF_Core.Repositories;
using UnniversitySystem_EF_Core.Services;

namespace UnniversitySystem_EF_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //to create a new instance of UniversityDbContext ...
            using UniversityDbContext context = new UniversityDbContext();
            //to ensure the database is created ...
            context.Database.EnsureCreated();
            //to create a new instance of StudentRepostriy and injecte it with context ...  
            IStudentRepostriy studentRepository = new StudentRepostriy(context);
            //to create a new instance of StudentService and injecte it with studentRepository ...
            IStudentService studentService = new StudentService(studentRepository);
            //to create system menu ...
            bool exit = true;
            do
            {
                char choice;
                Console.Clear();
                Console.WriteLine("Welcome to University System");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. View Student By ID");
                Console.WriteLine("4. Update Student Name");
                Console.WriteLine("5. Update Student Marks");
                Console.WriteLine("6. Update Student Email");
                Console.WriteLine("7. Delete Student");
                Console.WriteLine("0. Exit");
                //to get user choice ...
                choice = Validation.CharValidation("your choice");
                switch (choice) 
                {
                    case '1':
                        //to add a new student ...
                        string s_name = Validation.StringNamingValidation("student name");
                        Gender s_gender;
                        string g = Validation.StringNamingValidation("student gender (Male/Female)");
                        //to set student gender ...
                        if(g == "male" || g == "Male")
                        {
                            s_gender = Gender.Male;
                        }
                        else
                        {
                            s_gender = Gender.Female;
                        }
                        int s_mark = Validation.IntValidation("student marks");
                        string s_email = Validation.EmailValidation("student email");
                        studentService.AddStudent(s_name, s_gender, s_mark, s_email);
                        Console.WriteLine("Student added successfully!");
                        Additional.HoldScreen();
                        break;
                    case '2':
                        //to view all students ...
                        List<Student> students = studentService.GetAllStudents();
                        //to check if there are any students ...
                        if(students.Count < 0)
                        {
                            Console.WriteLine("No students found.");
                            Additional.HoldScreen();
                            break;
                        }
                        //to display all students ...
                        Console.WriteLine("List of Students:");
                        for(int i = 0; i < students.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {students[i].StudentName} - {students[i].StudentEmail} - {students[i].StudentMarkes} - {students[i].StudentGender}");
                        }
                        break;
                    case '3':
                        //to view a student by id ...
                        int id = Validation.IntValidation("student id");
                        Student student = studentService.GetStudentById(id);
                        //to check if the student exists ...
                        if(student == null)
                        {
                            Console.WriteLine("Student not found.");
                            Additional.HoldScreen();
                            break;
                        }
                        //to display the student details ...
                        Console.WriteLine($"Student Details:\nName: {student.StudentName}\nEmail: {student.StudentEmail}\nMarks: {student.StudentMarkes}\nGender: {student.StudentGender}");
                        break;
                    case '4':
                        //to update a student name ...
                        int updateId = Validation.IntValidation("student id");
                        string newName = Validation.StringNamingValidation("new student name");
                        studentService.UpdateStudentName(updateId, newName);
                        Console.WriteLine("Student name updated successfully!");
                        Additional.HoldScreen();
                        break;
                    case '5':
                        //to update a student marks ...
                        int updateMarksId = Validation.IntValidation("student id");
                        int newMarks = Validation.IntValidation("new student marks");
                        studentService.UpdateStudentMarks(updateMarksId, newMarks);
                        Console.WriteLine("Student marks updated successfully!");
                        Additional.HoldScreen();
                        break;
                    case '6':
                        //to update a student email ...
                        int updateEmailId = Validation.IntValidation("student id");
                        string newEmail = Validation.EmailValidation("new student email");
                        studentService.UpdateStudentEmail(updateEmailId, newEmail);
                        Console.WriteLine("Student email updated successfully!");
                        Additional.HoldScreen();
                        break;
                    case '7':
                        //to delete a student ...
                        int deleteId = Validation.IntValidation("student id");
                        studentService.DeleteStudent(deleteId);
                        Console.WriteLine("Student deleted successfully!");
                        Additional.HoldScreen();
                        break;
                    case '0':
                        //to exit the system ...
                        exit = false;
                        Console.WriteLine("Exiting the system ... Godby(^0^)");
                        Additional.HoldScreen();
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        Additional.HoldScreen();
                        break;

                }



            } while (exit);
        }
    }
}
