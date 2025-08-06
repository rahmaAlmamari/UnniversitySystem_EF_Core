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
                        //void AddStudent(string name, Gender gender, int mark, string email);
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
                }



            } while (exit);
        }
    }
}
